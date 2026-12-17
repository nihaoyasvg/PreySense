using PreySense.Core.Configuration;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using PreySense.Helpers;

namespace PreySense.Frontend.Services;

public static class CustomUpdateCheckService
{
    public const string CurrentCustomVersion = "3.4.5.14";
    public static string DisplayVersion => "v" + CurrentCustomVersion;

    internal const string LatestReleaseApi = "https://api.github.com/repos/nihaoyasvg/PreySense/releases/latest";
    internal const string ReleasesUrl = "https://github.com/nihaoyasvg/PreySense/releases";

    private static readonly HttpClient SharedClient = CreateClient();
    private static readonly SemaphoreSlim OperationLock = new(1, 1);
    private static readonly object ActiveCtsGate = new();
    private static CancellationTokenSource? _activeCts;
    private static Task<UpdateState>? _inFlightCheck;
    private static Views.UpdateWindow? _window;

    public static UpdateState State { get; private set; } = UpdateState.Idle;
    public static UpdateReleaseInfo? AvailableRelease { get; private set; }
    public static string? ErrorMessage { get; private set; }

    public static bool IsUpdateAvailable => AvailableRelease is not null && State == UpdateState.UpdateAvailable;

    public static bool HasUnreadUpdate =>
        IsUpdateAvailable &&
        AvailableRelease is { } release &&
        !string.Equals(
            ConfigurationService.Instance.GetCurrent().General.LastSeenCustomUpdateTag,
            release.TagName,
            StringComparison.OrdinalIgnoreCase);

    public static event EventHandler? StateChanged;

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PreySense-Custom");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static void MarkUpdateSeen()
    {
        if (AvailableRelease is not { } release || string.IsNullOrWhiteSpace(release.TagName))
            return;

        string? existing = ConfigurationService.Instance.GetCurrent().General.LastSeenCustomUpdateTag;
        if (string.Equals(existing, release.TagName, StringComparison.OrdinalIgnoreCase))
            return;

        ConfigurationService.Instance.ScheduleUpdate(cfg => cfg.General.LastSeenCustomUpdateTag = release.TagName);
        RaiseStateChanged();
    }

    public static void DismissAvailableUpdate()
    {
        MarkUpdateSeen();
    }

    public static void CancelCurrentOperation()
    {
        lock (ActiveCtsGate)
        {
            try { _activeCts?.Cancel(); }
            catch { }
        }
    }

    public static bool ShowUpdateWindow(Window owner)
    {
        if (Application.Current is null)
            return false;

        if (_window is { IsLoaded: true } existing)
        {
            if (existing.WindowState == WindowState.Minimized)
                existing.WindowState = WindowState.Normal;
            existing.Activate();
            MarkUpdateSeen();
            return true;
        }

        var win = new Views.UpdateWindow(Views.UpdateChannel.Custom)
        {
            Owner = owner
        };
        win.Closed += (_, _) =>
        {
            if (ReferenceEquals(_window, win))
                _window = null;
            MarkUpdateSeen();
        };
        _window = win;
        win.Show();
        MarkUpdateSeen();
        return true;
    }

    public static void OpenDownloadOrReleasePage()
    {
        string url = AvailableRelease?.DownloadUrl ?? AvailableRelease?.HtmlUrl ?? ReleasesUrl;
        if (!UpdateCheckService.IsTrustedGitHubUrl(url))
            url = ReleasesUrl;

        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            AppLogger.Warn($"Failed to open custom release URL: {ex.Message}");
        }
    }

    public static Task<UpdateState> CheckNowAsync(bool userInitiated = false, CancellationToken cancellationToken = default)
    {
        lock (ActiveCtsGate)
        {
            if (_inFlightCheck is { IsCompleted: false } existing)
                return existing;
            var task = CheckCoreAsync(userInitiated, cancellationToken);
            _inFlightCheck = task;
            return task;
        }
    }

    private static async Task<UpdateState> CheckCoreAsync(bool userInitiated, CancellationToken externalToken)
    {
        await OperationLock.WaitAsync(externalToken);
        CancellationTokenSource? opCts = null;
        CancellationTokenSource? linkedCts = null;
        var ct = externalToken;
        try
        {
            opCts = new CancellationTokenSource();
            lock (ActiveCtsGate)
            {
                _activeCts?.Dispose();
                _activeCts = opCts;
            }
            linkedCts = CancellationTokenSource.CreateLinkedTokenSource(opCts.Token, externalToken);
            ct = linkedCts.Token;

            ErrorMessage = null;
            SetState(UpdateState.Checking);

            using var response = await SharedClient.GetAsync(LatestReleaseApi, HttpCompletionOption.ResponseHeadersRead, ct);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                AvailableRelease = null;
                return SetState(UpdateState.UpToDate);
            }
            if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
                return Fail(Loc("Update_Error_RateLimit", "GitHub rate limit reached. Please try again later."));
            if (!response.IsSuccessStatusCode)
                return Fail(LocalizationService.Format("Update_Error_Server_0", (int)response.StatusCode));

            string json = await response.Content.ReadAsStringAsync(ct);
            var parsed = ParseCustomRelease(json, out bool isUpToDate, out string? parseError);
            if (parseError is not null)
                return Fail(parseError);

            if (isUpToDate || parsed is null)
            {
                AvailableRelease = null;
                return SetState(UpdateState.UpToDate);
            }

            AvailableRelease = parsed;
            return SetState(UpdateState.UpdateAvailable);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return Fail(Loc("Update_Error_Offline", "Could not connect to GitHub. Check your internet connection and try again."));
        }
        catch (OperationCanceledException)
        {
            return SetState(UpdateState.Cancelled);
        }
        catch (HttpRequestException)
        {
            return Fail(Loc("Update_Error_Offline", "Could not connect to GitHub. Check your internet connection and try again."));
        }
        catch (Exception ex)
        {
            AppLogger.Error("Custom update check failed", ex);
            return Fail(Loc("Update_Error_Generic", "Unable to check for updates right now."));
        }
        finally
        {
            linkedCts?.Dispose();
            if (opCts is not null)
            {
                lock (ActiveCtsGate)
                {
                    if (ReferenceEquals(_activeCts, opCts))
                        _activeCts = null;
                    opCts.Dispose();
                }
            }
            OperationLock.Release();
        }
    }

    private static UpdateReleaseInfo? ParseCustomRelease(string json, out bool isUpToDate, out string? error)
    {
        isUpToDate = false;
        error = null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            string tagName = root.TryGetProperty("tag_name", out var tagEl) ? tagEl.GetString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(tagName))
            {
                isUpToDate = true;
                return null;
            }

            Version remoteVersion = ParseLooseVersion(tagName);
            Version localVersion = ParseLooseVersion(CurrentCustomVersion);

            if (remoteVersion <= localVersion)
            {
                isUpToDate = true;
                return null;
            }

            DateTimeOffset? publishedAt = null;
            if (root.TryGetProperty("published_at", out var pubEl) &&
                DateTimeOffset.TryParse(pubEl.GetString(), out var dt))
            {
                publishedAt = dt;
            }

            string htmlUrl = root.TryGetProperty("html_url", out var htmlEl) && !string.IsNullOrWhiteSpace(htmlEl.GetString())
                ? htmlEl.GetString()!
                : ReleasesUrl;

            string body = root.TryGetProperty("body", out var bodyEl) ? bodyEl.GetString() ?? "" : "";

            string assetName = "PreySense.exe";
            string downloadUrl = htmlUrl;
            long? assetSize = null;

            if (root.TryGetProperty("assets", out var assetsEl) && assetsEl.ValueKind == JsonValueKind.Array)
            {
                JsonElement? best = null;
                foreach (var item in assetsEl.EnumerateArray())
                {
                    string name = item.TryGetProperty("name", out var nEl) ? nEl.GetString() ?? "" : "";
                    if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                    {
                        best = item;
                        break;
                    }
                    if (best is null && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                        best = item;
                }
                if (best is { } chosen)
                {
                    if (chosen.TryGetProperty("name", out var nEl) && !string.IsNullOrWhiteSpace(nEl.GetString()))
                        assetName = nEl.GetString()!;
                    if (chosen.TryGetProperty("browser_download_url", out var uEl) && !string.IsNullOrWhiteSpace(uEl.GetString()))
                        downloadUrl = uEl.GetString()!;
                    if (chosen.TryGetProperty("size", out var sEl) && sEl.TryGetInt64(out long sz))
                        assetSize = sz;
                }
            }

            return new UpdateReleaseInfo(
                remoteVersion,
                tagName,
                publishedAt,
                htmlUrl,
                body,
                assetName,
                downloadUrl,
                assetSize,
                null);
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return null;
        }
    }

    private static Version ParseLooseVersion(string raw)
    {
        var match = Regex.Match(raw ?? "", @"\d+(?:\.\d+){1,3}");
        if (match.Success && Version.TryParse(match.Value, out var parsed))
            return parsed;
        return new Version(0, 0);
    }

    private static UpdateState Fail(string message)
    {
        ErrorMessage = message;
        return SetState(UpdateState.Failed);
    }

    private static UpdateState SetState(UpdateState state)
    {
        State = state;
        RaiseStateChanged();
        return state;
    }

    private static void RaiseStateChanged() => StateChanged?.Invoke(null, EventArgs.Empty);

    private static string Loc(string key, string fallback)
    {
        string value = LocalizationService.Get(key);
        return string.Equals(value, key, StringComparison.Ordinal) ? fallback : value;
    }
}
