using System.Windows.Controls;
using TrayClockApp.Core;

namespace TrayClockApp.Labels;

public interface ILabel : IComponent
{
    /// <summary>菜单中显示的标签名。</summary>
    string DisplayName { get; }

    /// <summary>是否允许用户通过「选择显示标签」开关；自身会动态隐藏的标签为 false。</summary>
    bool CanUserToggle { get; }

    /// <summary>用户设定的显示开关。</summary>
    bool UserVisible { get; }

    /// <summary>设置用户开关并按结果刷新可见性（不留空位）。</summary>
    void SetUserVisible(bool visible);

    public TextBlock GetTextBlock();

    public void Update();
}
