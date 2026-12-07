using System.Windows.Forms;
using TrayClockApp.Core;
using TrayClockApp.Infra;
using ContextMenu = System.Windows.Controls.ContextMenu;
using MenuItem = System.Windows.Controls.MenuItem;

namespace TrayClockApp.Menus;

public class ShowHideMenuItem : MenuItemBase
{
    private const string Hide = "隐藏";
    private const string Show = "显示";

    public override void AddUiMenuItem(ContextMenu menu)
    {
        var visible = Window!.IsVisible;
        var item = new MenuItem
        {
            Header = visible ? Hide : Show,
            Icon = MenuIcon.Wpf(visible ? AppIcons.MenuHide : AppIcons.MenuShow)
        };
        item.Click += (_, _) => ToggleAndToast();
        menu.Items.Add(item);
    }

    public override void AddTrayMenuItem(ContextMenuStrip menu)
    {
        var item = MenuIcon.TrayItem(Window!.IsVisible ? Hide : Show, Glyph(Window.IsVisible), menu);
        item.Click += (_, _) =>
        {
            ToggleAndToast();
            item.Text = Window.IsVisible ? Hide : Show;
            MenuIcon.ApplyTo(item, Glyph(Window.IsVisible), menu);
        };
        menu.Items.Add(item);
    }

    private static string? Glyph(bool visible) => visible ? AppIcons.MenuHide : AppIcons.MenuShow;

    private void ToggleAndToast()
    {
        WindowUtil.ToggleVisibility(Window!);
        WindowUtil.ShowToast(Window!.IsVisible ? "已显示" : "已隐藏", TimeSpan.FromMilliseconds(1500));
    }
}
