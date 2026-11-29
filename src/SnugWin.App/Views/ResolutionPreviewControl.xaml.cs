using System;
using System.Text;
using System.Windows;
using SnugWin.Core.PhoneScreen;

namespace SnugWin.App.Views;

public partial class ResolutionPreviewControl : System.Windows.Controls.UserControl
{
    private const double BezelPadding = 6.0;
    private const double BaseTitleBarHeight = 28.0;
    private const double BaseTitleFontSize = 12.5;
    private const double BaseCodeFontSize = 12.0;
    private const double BaseCodeLineHeight = 17.5;

    private static readonly string[] SampleLines =
    [
        "PS C:\\snug-win> dotnet build -c Release",
        "  正在确定要还原的项目...",
        "  SnugWin.Core -> bin\\Release\\SnugWin.Core.dll",
        "  SnugWin.Windows -> bin\\Release\\SnugWin.Windows.dll",
        "  SnugWin.App -> bin\\Release\\SnugWin.App.dll",
        "已成功生成。 0 个警告，0 个错误 (2.41 秒)",
        "PS C:\\snug-win> dotnet test -c Release --no-build",
        "  测试运行成功。测试总数: 412，通过: 412 (0.84 秒)",
        "PS C:\\snug-win> git log --oneline -4",
        "e0686c1 新增：手机、平板屏分辨率可调，先预览后生效",
        "8d1fd25 修复：最小化与全屏切换时不再误判窗口关闭",
        "5909e30 改进：电脑屏 App 资源库移至左边缘小竖条",
        "4547049 新增：支持最多 4 块虚拟屏独立管理",
        "PS C:\\snug-win> Get-Content snug.log -Tail 4 -Wait",
        "21:04:15 [INFO] 虚拟屏「Snug 手机屏」#101 已就绪",
        "21:04:16 [INFO] 换档平滑切换 660 × 1161 点 (1320×2322)",
        "21:04:18 [INFO] 触控手势区域更新，单指滚动与长按就绪",
        ""
    ];

    private ScreenResolution? _resolution;
    private int _width;

    public ResolutionPreviewControl()
    {
        InitializeComponent();
        SizeChanged += (_, _) => RenderPreview();
    }

    public static System.Windows.Size ComputeBoxSize(ScreenResolution resolution, System.Windows.Size space)
    {
        var full = resolution.Size(resolution.MinWidth);
        double availW = Math.Max(0, space.Width - 2 * BezelPadding);
        double availH = Math.Max(0, space.Height - 2 * BezelPadding);
        if (availW <= 1 || availH <= 1 || full.Width <= 1 || full.Height <= 1)
            return new System.Windows.Size(0, 0);

        double scale = Math.Min(1.0, Math.Min(availW / full.Width, availH / full.Height));
        return new System.Windows.Size(
            Math.Round(full.Width * scale) + 2 * BezelPadding,
            Math.Round(full.Height * scale) + 2 * BezelPadding);
    }

    public void UpdatePreview(ScreenResolution resolution, int width)
    {
        _resolution = resolution;
        _width = width;
        RenderPreview();
    }

    private void RenderPreview()
    {
        if (_resolution is null) return;
        double availW = ActualWidth;
        double availH = ActualHeight;
        if (availW <= 20 || availH <= 20) return;

        var box = ComputeBoxSize(_resolution, new System.Windows.Size(availW, availH));
        double innerW = Math.Max(40, box.Width - 2 * BezelPadding);
        double innerH = Math.Max(40, box.Height - 2 * BezelPadding);

        BezelBorder.Width = box.Width;
        BezelBorder.Height = box.Height;
        ScreenBorder.Width = innerW;
        ScreenBorder.Height = innerH;

        double s = innerW / Math.Max(1, _width);
        double titleH = Math.Max(10, BaseTitleBarHeight * s);
        TitleBarRow.Height = new GridLength(titleH);
        TitleBarText.FontSize = Math.Max(5.5, BaseTitleFontSize * s);

        double dotSize = Math.Max(3.0, 6.5 * s);
        double dotGap = Math.Max(1.5, 4.0 * s);
        DotRed.Width = DotRed.Height = dotSize;
        DotYellow.Width = DotYellow.Height = dotSize;
        DotGreen.Width = DotGreen.Height = dotSize;
        DotRed.Margin = new Thickness(0, 0, dotGap, 0);
        DotYellow.Margin = new Thickness(0, 0, dotGap, 0);
        TrafficDots.Margin = new Thickness(Math.Max(4, 9 * s), 0, 0, 0);

        double codeFontSize = Math.Max(4.8, BaseCodeFontSize * s);
        double lineHeight = Math.Max(6.5, BaseCodeLineHeight * s);
        CodeText.FontSize = codeFontSize;
        CodeText.LineHeight = lineHeight;
        CodeText.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        CodeText.Margin = new Thickness(Math.Max(4, 10 * s), Math.Max(3, 7 * s), Math.Max(4, 10 * s), 0);

        int lineCount = Math.Clamp((int)Math.Ceiling(Math.Max(1, innerH - titleH) / lineHeight) + 1, 6, 80);
        CodeText.Text = BuildSample(lineCount);
    }

    private static string BuildSample(int lines)
    {
        var sb = new StringBuilder(lines * 48);
        for (int i = 0; i < lines; i++)
        {
            if (i > 0) sb.Append('\n');
            sb.Append(SampleLines[i % SampleLines.Length]);
        }
        return sb.ToString();
    }
}
