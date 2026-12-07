using System.Windows.Media;
using TrayClockApp.Core;

namespace TrayClockApp.Labels;

public class TimeLabel : LabelBase
{
    public override string DisplayName => "时间";

    public override void Init()
    {
        base.Init();
        Text.Text = AppIcons.Time + "--:--:--";
        Text.Foreground = Brushes.Yellow;
    }

    public override void Update()
    {
        Text.Text = AppIcons.Time + DateTime.Now.ToString("HH:mm:ss");
    }
}
