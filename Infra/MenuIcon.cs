using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TrayClockApp.Core;
using DrawingBitmap = System.Drawing.Bitmap;
using DrawingBrush = System.Drawing.SolidBrush;
using DrawingColor = System.Drawing.Color;
using DrawingFont = System.Drawing.Font;
using DrawingGraphics = System.Drawing.Graphics;
using DrawingSize = System.Drawing.Size;
using DrawingStringFormat = System.Drawing.StringFormat;
using TrayItem = System.Windows.Forms.ToolStripMenuItem;
using TrayMenu = System.Windows.Forms.ContextMenuStrip;

namespace TrayClockApp.Infra;

/// <summary>
/// 根级菜单项左侧图标。字符取自 <see cref="AppIcons"/> 的单色符号，颜色不写死，随菜单文字色。
/// 两套菜单的落点不同：WPF 有独立图标列，用 MenuItem.Icon；WinForms 没有图标列，
/// 把字符塞进文本会让每项文字起始位置随字形宽度跳动，故渲染成位图放进 ToolStripMenuItem.Image。
/// </summary>
public static class MenuIcon
{
    private static readonly FontFamily SymbolFont = new(AppIcons.SymbolFontFamily);

    private static readonly Dictionary<(string Glyph, int Color, int Width, int Height), DrawingBitmap> Cache = [];

    /// <summary>WPF 图标元素；符号不可用时返回 null，菜单项按无图标排版。</summary>
    public static TextBlock? Wpf(string? glyph)
    {
        if (string.IsNullOrEmpty(glyph)) return null;

        return new TextBlock
        {
            Text = glyph,
            FontFamily = SymbolFont,
            FontSize = 14,
            Width = 16,
            TextAlignment = TextAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
            // 不设 Foreground：由 MenuItem 继承菜单文字颜色，浅色/深色主题都能自动跟随
        };
    }

    /// <summary>托盘菜单项：文本保持原样，图标走图片列（位图按当前 DPI 渲染，颜色取菜单前景色）。</summary>
    public static TrayItem TrayItem(string text, string? glyph, TrayMenu menu)
    {
        var item = new TrayItem(text);
        ApplyTo(item, glyph, menu);
        return item;
    }

    /// <summary>给已存在的托盘菜单项设置/更新图标（文案随状态变化时用）。</summary>
    public static void ApplyTo(TrayItem item, string? glyph, TrayMenu menu)
    {
        if (string.IsNullOrEmpty(glyph))
        {
            item.Image = null;
            return;
        }

        var (cell, dpi) = ResolveIconCell(menu);
        item.Image = GlyphImage(glyph, menu.Font, menu.ForeColor, cell, dpi);
        item.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
    }

    /// <summary>
    /// 按菜单当前 DPI 现算图标格（16 逻辑像素 × 缩放），并写回菜单的 ImageScalingSize：
    /// 显示缩放变化后重新构建菜单时图标格与位图一起重建，不会拿旧尺寸的位图拉伸显示。
    /// </summary>
    private static (DrawingSize Cell, int Dpi) ResolveIconCell(TrayMenu menu)
    {
        var dpi = menu.DeviceDpi > 0 ? menu.DeviceDpi : 96;
        var side = Math.Max(16, (int)Math.Round(16 * dpi / 96.0, MidpointRounding.AwayFromZero));
        var cell = new DrawingSize(side, side);

        if (menu.ImageScalingSize != cell) menu.ImageScalingSize = cell;
        return (cell, dpi);
    }

    /// <summary>把符号字符渲染成图标列大小的透明位图（按字形/颜色/尺寸缓存）。</summary>
    private static DrawingBitmap GlyphImage(string glyph, DrawingFont menuFont, DrawingColor color, DrawingSize cell, int dpi)
    {
        var key = (glyph, color.ToArgb(), cell.Width, cell.Height);
        if (Cache.TryGetValue(key, out var cached)) return cached;

        var bitmap = new DrawingBitmap(cell.Width, cell.Height);
        bitmap.SetResolution(dpi, dpi);

        using var graphics = DrawingGraphics.FromImage(bitmap);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        // 字形约占图标格的 87%，与 WPF 侧 14 号图标字 / 12 号菜单文字的比例一致
        using var font = new DrawingFont(AppIcons.SymbolFontFamily, menuFont.SizeInPoints + 1.5f);
        using var brush = new DrawingBrush(color);
        graphics.DrawString(glyph, font, brush,
            new System.Drawing.RectangleF(0, 0, cell.Width, cell.Height),
            new DrawingStringFormat
            {
                Alignment = System.Drawing.StringAlignment.Center,
                LineAlignment = System.Drawing.StringAlignment.Center
            });

        Cache[key] = bitmap;
        return bitmap;
    }
}
