using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Ysfire.PortProxy.Shared;

public class LoadingCircle : ContentControl
{
    #region Fields

    // 圆点的数量
    public static readonly DependencyProperty DotCountProperty =
        DependencyProperty.Register("DotCount", typeof(int), typeof(LoadingCircle),
            new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.AffectsRender));

    // 圆点初始位置的偏移角度
    public static readonly DependencyProperty DotOffSetProperty =
        DependencyProperty.Register("DotOffSet", typeof(double), typeof(LoadingCircle),
            new FrameworkPropertyMetadata(60.0, FrameworkPropertyMetadataOptions.AffectsRender));

    protected readonly Canvas PrivateCanvas = new() { ClipToBounds = true };
    protected Storyboard Storyboard;

    #endregion Fields

    #region Constructors

    public LoadingCircle()
    {
        Content = PrivateCanvas;
    }

    #endregion Constructors

    #region Properties

    public int DotCount
    {
        get => (int)GetValue(DotCountProperty);
        set => SetValue(DotCountProperty, value);
    }

    public double DotOffSet
    {
        get => (double)GetValue(DotOffSetProperty);
        set => SetValue(DotOffSetProperty, value);
    }

    #endregion Properties

    #region Methods

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        UpdateDots();
    }

    protected Ellipse CreateEllipse()
    {
        var ellipse = new Ellipse()
        {
            Width = 10,
            Height = 10
        };
        if (TryFindResource("PrimaryBrush") is Brush brush)
        {
            ellipse.SetValue(Shape.FillProperty, brush);
        }
        ellipse.SetValue(Shape.StrokeThicknessProperty, .0);
        ellipse.SetValue(Shape.StrokeProperty, new SolidColorBrush(Colors.Black));
        return ellipse;
    }

    private void UpdateDots()
    {
        // 下面5个变量，也可以写成 DependencyProperty ,以便在xaml文件里面动态修改
        var dotCount = DotCount;

        // 圆点数量
        double dotInterval = 30.0;

        // 两个圆点之间的距离
        double dotSpeed = 4.0;

        // 完成一次动画用时，圆点转两圈的时间
        double dotDelayTime = 90.0;

        // 两个圆点执行动画的时间间隔
        bool needHidden = true;

        // 完成一次动画，是否要隐藏一下
        if (dotCount < 1) return;

        // 没有圆点，不用执行了
        PrivateCanvas.Children.Clear();

        // 先清空
        var easeOut = new PowerEase { EasingMode = EasingMode.EaseOut };
        var easeIn = new PowerEase { EasingMode = EasingMode.EaseIn };

        // 创建一个一直重复的动画
        Storyboard = new Storyboard() { RepeatBehavior = RepeatBehavior.Forever };

        // 逐个创建圆点
        for (int i = 0; i < dotCount; i++)
        {
            // 创建一个Border
            var border = CreateBorder(i, dotInterval, needHidden);

            // 关键帧动画
            var framesMove = new DoubleAnimationUsingKeyFrames()
            {
                // 每个圆点，动画开始的时间间隔不同
                BeginTime = TimeSpan.FromMilliseconds(dotDelayTime * i)
            };

            // 每个圆点，起始位置(角度)不同
            var subAngle = -dotInterval * i;

            // 开始位置
            var frame0 = new LinearDoubleKeyFrame()
            {
                Value = subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero)
            };

            // 开始位置到第一次匀速开始
            var frame1 = new EasingDoubleKeyFrame()
            {
                EasingFunction = easeOut,
                Value = 180 + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed * (0.75 / 7)))
            };

            // 第一次匀速开始到第一次匀速结束
            var frame2 = new LinearDoubleKeyFrame()
            {
                Value = 180 + DotOffSet + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed * (2.75 / 7)))
            };

            // 第一次匀速结束到匀加速结束
            var frame3 = new EasingDoubleKeyFrame()
            {
                EasingFunction = easeIn,
                Value = 360 + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed * (3.5 / 7)))
            };

            // 匀加速结束到匀减速结束
            var frame4 = new EasingDoubleKeyFrame()
            {
                EasingFunction = easeOut,
                Value = 540 + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed * (4.25 / 7)))
            };

            // 匀减速结束到第二次匀速结束
            var frame5 = new LinearDoubleKeyFrame()
            {
                Value = 540 + DotOffSet + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed * (6.25 / 7)))
            };

            // 第二次匀速结束到匀加速结束
            var frame6 = new EasingDoubleKeyFrame()
            {
                EasingFunction = easeIn,
                Value = 720 + subAngle,
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed))
            };

            // 添加关键帧
            framesMove.KeyFrames.Add(frame0); framesMove.KeyFrames.Add(frame1);
            framesMove.KeyFrames.Add(frame2); framesMove.KeyFrames.Add(frame3);
            framesMove.KeyFrames.Add(frame4);
            framesMove.KeyFrames.Add(frame5); framesMove.KeyFrames.Add(frame6);

            // 设置动画的目标控件
            Storyboard.SetTarget(framesMove, border);

            // 设置动画的目标属性
            Storyboard.SetTargetProperty(framesMove, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(RotateTransform.Angle)"));
            Storyboard.Children.Add(framesMove); if (needHidden)
            {
                // 隐藏一段时间
                var frame7 = new DiscreteObjectKeyFrame
                {
                    Value = Visibility.Collapsed,
                    KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed))
                };
                var frame8 = new DiscreteObjectKeyFrame
                {
                    Value = Visibility.Collapsed,
                    KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(dotSpeed + 0.4))
                };
                var frame9 = new DiscreteObjectKeyFrame
                {
                    Value = Visibility.Visible,
                    KeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero)
                };
                var framesVisibility = new ObjectAnimationUsingKeyFrames
                {
                    BeginTime = TimeSpan.FromMilliseconds(dotDelayTime * i)
                };

                framesVisibility.KeyFrames.Add(frame9);
                framesVisibility.KeyFrames.Add(frame7);
                framesVisibility.KeyFrames.Add(frame8);

                Storyboard.SetTarget(framesVisibility, border);
                Storyboard.SetTargetProperty(framesVisibility, new PropertyPath("(UIElement.Visibility)"));

                Storyboard.Children.Add(framesVisibility);
            }

            PrivateCanvas.Children.Add(border);
        }
        Storyboard.Begin();
    }

    private Border CreateBorder(int index, double dotInterval, bool needHidden)
    {
        //  创建一个圆点
        var ellipse = CreateEllipse();
        ellipse.HorizontalAlignment = HorizontalAlignment.Center;
        ellipse.VerticalAlignment = VerticalAlignment.Bottom;

        //  计算初始位置
        var rt = new RotateTransform() { Angle = -dotInterval * index };
        var myTransGroup = new TransformGroup();
        myTransGroup.Children.Add(rt);

        //  创建一个border,并把圆点添加到border上
        var border = new Border()
        {
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = myTransGroup,
            Child = ellipse,
            Visibility = needHidden
                ? Visibility.Collapsed
                : Visibility.Visible
        };

        //  绑定border的宽度高度
        border.SetBinding(WidthProperty, new Binding("Width") { Source = this });
        border.SetBinding(HeightProperty, new Binding("Height") { Source = this });
        return border;
    }

    #endregion Methods
}