using System.Windows;
using System.Windows.Media;

namespace TrayClockApp.Core;

public static class AppIcons
{
    public static bool PlainText { get; private set; } = Constants.DefaultPlainTextIcons;

    /// <summary>菜单图标所用字体：单色符号字体，字形随文字颜色变化（emoji 字体做不到这点）。</summary>
    public const string SymbolFontFamily = "Segoe UI Symbol";

    /// <summary>符号字体是否可用；不可用时菜单图标返回 null，避免渲染成方块。</summary>
    public static bool SymbolGlyphsAvailable { get; private set; } = true;

    private static readonly string[] EmojiFontCandidates = ["Segoe UI Emoji", "Noto Emoji"];

    public static void SetPlainText(bool plainText) => PlainText = plainText;

    public static void Initialize()
    {
        if (!IsFontAvailable(SymbolFontFamily))
        {
            SymbolGlyphsAvailable = false;
            Console.Error.WriteLine($"未检测到 {SymbolFontFamily} 字体，菜单图标已禁用");
        }

        if (IsAnyFontAvailable(EmojiFontCandidates)) return;

        PlainText = true;
        Console.Error.WriteLine("未检测到可用的 emoji 字体，已自动启用纯文本图标模式");
    }

    private static bool IsFontAvailable(string familyName)
    {
        return new Typeface(new FontFamily(familyName), FontStyles.Normal, FontWeights.Normal,
            FontStretches.Normal).TryGetGlyphTypeface(out _);
    }

    private static bool IsAnyFontAvailable(string[] familyNames) => familyNames.Any(IsFontAvailable);

    // ---------- 图标字符（emoji / 纯文本两套） ----------

    /// <summary>时钟。</summary>
    public static string Time => PlainText ? "[T] " : "\U0001F551";

    /// <summary>网络。</summary>
    public static string Network => PlainText ? "[N] " : "\U0001F310";

    /// <summary>内存。</summary>
    public static string Memory => PlainText ? "[M] " : "\U0001F4BE";

    /// <summary>电池。</summary>
    public static string Battery => PlainText ? "[B] " : "\U0001F50B";

    /// <summary>未检测到电池。</summary>
    public static string NoBattery => PlainText ? "[x]" : "\U0001F6AB";

    /// <summary>已接通交流电源。</summary>
    public static string PowerOnLine => PlainText ? "[AC]" : "\U0001F50C";

    /// <summary>电池正在充电。</summary>
    public static string Charging => PlainText ? "[CHG]" : "\u26A1";

    /// <summary>整机功耗。</summary>
    public static string Power => PlainText ? "[P] " : "\U0001F4A1";

    /// <summary>保持屏幕常亮已开启。</summary>
    public static string KeepScreenOn => PlainText ? "[SCR] " : "\U0001F506";

    /// <summary>保持系统运行已开启（末尾 VS16 强制 emoji 变体，避免渲染成黑白文本字形）。</summary>
    public static string KeepSystemRun => PlainText ? "[SYS] " : "\U0001F6E1\uFE0F";

    // ---------- 根级菜单图标（单色符号，跟随菜单文字颜色） ----------
    // 与上面的标签图标是两套：emoji 自带颜色，无法跟随菜单文字色/深色主题，故菜单改用符号字体。
    // 符号字体缺失时返回 null，菜单项退化为无图标排版。

    /// <summary>显示（窗口当前可见，点击将隐藏）。</summary>
    public static string? MenuShow => Symbol("\u25C9");

    /// <summary>隐藏（窗口当前不可见，点击将显示）。</summary>
    public static string? MenuHide => Symbol("\u25CB");

    /// <summary>交互开关。</summary>
    public static string? MenuInteraction => Symbol("\u2316");

    /// <summary>界面。</summary>
    public static string? MenuUi => Symbol("\u2699");

    /// <summary>防烧屏。</summary>
    public static string? MenuAntiBurnIn => Symbol("\u2600");

    /// <summary>不透明度。</summary>
    public static string? MenuOpacity => Symbol("\u25D0");

    /// <summary>网络接口。</summary>
    public static string? MenuNetworkInterface => Symbol("\u21C5");

    /// <summary>电源（电池设备选择）。</summary>
    public static string? MenuPowerSource => Symbol("\u23FB");

    /// <summary>功耗（符号字体里有该字形，渲染为单色，不会变成彩色 emoji）。</summary>
    public static string? MenuPowerUsage => Symbol("\u26A1");

    /// <summary>更多。</summary>
    public static string? MenuMore => Symbol("\u22EF");

    /// <summary>置顶。</summary>
    public static string? MenuToFront => Symbol("\u2912");

    /// <summary>关于。</summary>
    public static string? MenuAbout => Symbol("\u24D8");

    /// <summary>重启。</summary>
    public static string? MenuRestart => Symbol("\u21BB");

    /// <summary>退出。</summary>
    public static string? MenuExit => Symbol("\u23CF");

    private static string? Symbol(string glyph) => SymbolGlyphsAvailable ? glyph : null;
}
