using System.Windows.Forms;
using TrayClockApp.Core;
using TrayClockApp.Infra;

namespace TrayClockApp.Menus;

public class ExitMenuItem : MenuItemBase
{
    public override void AddTrayMenuItem(ContextMenuStrip menu)
    {
        menu.Items.Add(new ToolStripSeparator());

        var item = MenuIcon.TrayItem("退出", AppIcons.MenuExit, menu);
        item.Click += (_, _) => EventBus.Publish(EventType.Exit);
        menu.Items.Add(item);
    }
}
