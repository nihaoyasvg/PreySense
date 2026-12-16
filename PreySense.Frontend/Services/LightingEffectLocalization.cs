using System;
using System.Collections.Generic;

namespace PreySense.Frontend.Services;

/// <summary>
/// Provides Simplified Chinese localization for Lighting Studio effect names and typing overlays,
/// while preserving the original English names when English is selected.
/// </summary>
public static class LightingEffectLocalization
{
    private static readonly Dictionary<string, string> ZhCnNames = new(StringComparer.OrdinalIgnoreCase)
    {
        // Core / Basic
        ["mode"] = "性能模式联动",
        ["__NONE__"] = "无",
        ["static"] = "静态纯色",
        ["custom"] = "自定义按键涂色",
        ["animation"] = "自定义动画",
        ["startup-show"] = "开机灯光秀",

        // Hardware built-in (4-Zone & Per-Key)
        ["kb-static"] = "静态（硬件）",
        ["kb-breathing"] = "呼吸（硬件）",
        ["kb-neon"] = "霓虹波（硬件）",
        ["kb-wave"] = "彩虹波（硬件）",
        ["kb-ripple"] = "涟漪（硬件）",
        ["kb-zoom"] = "缩放（硬件）",
        ["kb-snake"] = "贪吃蛇（硬件）",
        ["kb-disco"] = "迪斯科（硬件）",
        ["kb-spot"] = "聚光（硬件）",
        ["kb-star"] = "星光（硬件）",

        // Zone / Nitro animated & nature & music & typing effects
        ["nitro-drift"] = "色彩漂移",
        ["nitro-sweep"] = "双色扫描",
        ["nitro-scanner"] = "雷达扫光",
        ["nitro-fill"] = "往复填充",
        ["nitro-lava"] = "熔岩灯",
        ["nitro-party"] = "派对闪耀",
        ["nitro-siren"] = "警灯闪烁",
        ["nitro-breathe-wave"] = "呼吸波浪",
        ["nitro-chase"] = "流光追逐",
        ["nitro-pastel"] = "粉彩梦境",
        ["nitro-comet"] = "彗星划过",
        ["nitro-ocean"] = "海洋涌浪",
        ["nitro-aurora"] = "北极光",
        ["nitro-candle"] = "烛光摇曳",
        ["nitro-day"] = "昼夜更替",
        ["nitro-embers"] = "余烬微光",
        ["nitro-forest"] = "林间微光",
        ["nitro-stars"] = "璀璨星空",
        ["nitro-music-zones"] = "音乐分区",
        ["nitro-beat"] = "节拍变色",
        ["nitro-music-meter"] = "音量电平表",
        ["nitro-music-flow"] = "音乐流光",
        ["nitro-type-flash"] = "分区闪烁",
        ["nitro-type-ripple"] = "横向涟漪",
        ["nitro-type-heat"] = "分区热力",
        ["nitro-type-speed"] = "打字速度",
        ["nitro-type-rainbow"] = "打字彩虹",

        // Animated / Classic effects
        ["aurora"] = "极光",
        ["breathing"] = "呼吸",
        ["fire"] = "火焰",
        ["fireball"] = "火球",
        ["gradient"] = "渐变",
        ["heartbeat"] = "心跳",
        ["lightning"] = "闪电",
        ["matrix"] = "黑客帝国雨",
        ["neon"] = "霓虹",
        ["pulse"] = "低音脉冲",
        ["radar"] = "雷达扫描",
        ["rainbow"] = "彩虹波浪",
        ["raindrop"] = "雨滴",
        ["reactive"] = "按键响应",
        ["ripple"] = "打字涟漪",
        ["ripples"] = "水波涟漪",
        ["snake"] = "贪吃蛇",
        ["snow"] = "飘雪",
        ["spectrum"] = "音乐频谱",
        ["spotlight"] = "聚光灯",
        ["stars"] = "闪烁星光",
        ["wave"] = "色彩波浪",

        // Ambient
        ["amb-breath-wave"] = "呼吸波浪",
        ["amb-candle"] = "烛光",
        ["amb-clouds"] = "流云",
        ["amb-deep-sea"] = "深海",
        ["amb-fireflies"] = "萤火虫",
        ["amb-lava"] = "熔岩灯",
        ["amb-moonlight"] = "月光",
        ["amb-sunset"] = "日落余晖",
        ["amb-tide"] = "潮汐",
        ["amb-zen"] = "禅意庭院",

        // Celebration
        ["cel-candy-cane"] = "拐杖糖",
        ["cel-colour-festival"] = "色彩节",
        ["cel-diyas"] = "节庆油灯",
        ["cel-festive-lights"] = "节日彩灯",
        ["cel-fireworks"] = "烟花",
        ["cel-hearts"] = "爱心",

        // Handy
        ["hnd-clock"] = "时钟",
        ["hnd-focus"] = "专注计时",
        ["hnd-gaming"] = "游戏按键高亮",
        ["hnd-night-light"] = "护眼夜灯",
        ["hnd-shortcuts"] = "快捷键高亮",
        ["hnd-typing-guide"] = "打字指法引导",

        // Music
        ["mus-aurora"] = "音乐极光",
        ["mus-bass-wave"] = "低音波浪",
        ["mus-beat-rings"] = "节拍光环",
        ["mus-circle"] = "环形频谱",
        ["mus-disco"] = "迪斯科舞池",
        ["mus-fire"] = "音乐火焰",
        ["mus-mirror"] = "镜像频谱",
        ["mus-mood"] = "氛围律动",
        ["mus-row-eq"] = "行级均衡器",
        ["mus-spectrogram"] = "声谱图",
        ["mus-treble-sparkle"] = "高音星闪",
        ["mus-vu"] = "VU 电平表",

        // Nature
        ["nat-bubbles"] = "气泡",
        ["nat-forest"] = "森林树冠",
        ["nat-frost"] = "寒霜",
        ["nat-lava-flow"] = "熔岩流",
        ["nat-leaves"] = "落叶",
        ["nat-meadow"] = "青青草地",
        ["nat-ocean"] = "海浪",
        ["nat-rainstorm"] = "暴雨",
        ["nat-reef"] = "珊瑚礁",
        ["nat-sunrise"] = "日出",
        ["nat-volcano"] = "火山",
        ["nat-waterfall"] = "瀑布",

        // Pattern
        ["pat-cells"] = "生命细胞",
        ["pat-checker"] = "棋盘格",
        ["pat-chevrons"] = "人字纹",
        ["pat-diamonds"] = "菱形阵列",
        ["pat-dissolve"] = "溶解消散",
        ["pat-interference"] = "干涉波纹",
        ["pat-kaleido"] = "万花筒",
        ["pat-moire"] = "摩尔纹",
        ["pat-plasma"] = "等离子体",
        ["pat-ribbons"] = "丝带流光",
        ["pat-spiral"] = "螺旋",
        ["pat-stripes"] = "斜向条纹",
        ["pat-tunnel"] = "光影隧道",
        ["pat-turning-gradient"] = "旋转渐变",

        // Retro
        ["ret-8bit-rainbow"] = "8 位像素彩虹",
        ["ret-blocks"] = "俄罗斯方块",
        ["ret-bounce"] = "弹跳小球",
        ["ret-life"] = "生命游戏",
        ["ret-loading"] = "加载进度条",
        ["ret-rally"] = "乒乓对战",
        ["ret-snake-hunt"] = "贪吃蛇觅食",
        ["ret-sort"] = "排序可视化",

        // Sci-Fi
        ["sci-charging"] = "能量充能",
        ["sci-circuit"] = "电路板脉冲",
        ["sci-data-stream"] = "数据流",
        ["sci-dna"] = "DNA 双螺旋",
        ["sci-glitch"] = "故障艺术",
        ["sci-hologram"] = "全息投影",
        ["sci-hud"] = "HUD 光环",
        ["sci-reactor"] = "反应堆核心",
        ["sci-scan-beam"] = "扫描光束",
        ["sci-terminal"] = "终端光标",

        // Space
        ["spc-black-hole"] = "黑洞",
        ["spc-constellations"] = "星座连线",
        ["spc-eclipse"] = "日食",
        ["spc-galaxy"] = "星系",
        ["spc-nebula"] = "星云",
        ["spc-orbits"] = "行星轨道",
        ["spc-pulsar"] = "脉冲星",
        ["spc-shooting-stars"] = "流星雨",
        ["spc-sun-surface"] = "太阳表面",
        ["spc-warp"] = "曲速跃迁",

        // Typing
        ["typ-arc"] = "电弧",
        ["typ-bloom"] = "光晕绽放",
        ["typ-chain"] = "连锁反应",
        ["typ-column"] = "纵列光柱",
        ["typ-fireworks"] = "按键烟花",
        ["typ-frost"] = "寒霜按键",
        ["typ-gravity"] = "重力坠落",
        ["typ-paint"] = "打字留色",
        ["typ-rainbow"] = "彩虹按键",
        ["typ-row-sweep"] = "整行扫描",
        ["typ-shadow"] = "暗影按键",
        ["typ-trail"] = "光迹拖尾",
        ["typing-burst"] = "星爆",
        ["typing-comet"] = "按键彗星",
        ["typing-confetti"] = "彩色纸屑",
        ["typing-cross"] = "十字准星",
        ["typing-fireball"] = "按键火球",
        ["typing-heatmap"] = "按键热力图",
        ["typing-lightning"] = "按键闪电",
        ["typing-sparkle"] = "星火闪烁",
        ["typing-splash"] = "水花飞溅",
    };

    private static readonly Dictionary<string, string> ZhCnStarterNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Sweep"] = "扫光波浪",
        ["Pulse"] = "全局脉冲",
        ["Ripple"] = "中心涟漪",
        ["Rainbow Drift"] = "彩虹漂移",
    };

    public static string GetStarterDisplayName(string starter)
    {
        if (IsSimplifiedChinese && ZhCnStarterNames.TryGetValue(starter, out string? zh))
            return zh;
        return starter;
    }

    public static bool IsSimplifiedChinese =>
        LocalizationService.CurrentLanguage.StartsWith("zh", StringComparison.OrdinalIgnoreCase);

    public static string GetDisplayName(string id, string defaultName)
    {
        if (string.Equals(id, "mode", StringComparison.OrdinalIgnoreCase))
            return LocalizationService.Get("Mode");
        if (string.Equals(id, "__NONE__", StringComparison.OrdinalIgnoreCase))
            return LocalizationService.Get("None");

        if (IsSimplifiedChinese && ZhCnNames.TryGetValue(id, out string? zh))
            return zh;

        return defaultName;
    }

    public static bool MatchesSearch(string id, string defaultName, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return true;
        if (defaultName.Contains(query, StringComparison.OrdinalIgnoreCase))
            return true;
        if (ZhCnNames.TryGetValue(id, out string? zh) && zh.Contains(query, StringComparison.OrdinalIgnoreCase))
            return true;
        string display = GetDisplayName(id, defaultName);
        return display.Contains(query, StringComparison.OrdinalIgnoreCase);
    }
}
