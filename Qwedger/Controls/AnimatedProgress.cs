using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Animation;

namespace Qwedger.Controls;

public static class AnimatedProgress
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.RegisterAttached("Value", typeof(double), typeof(AnimatedProgress), new PropertyMetadata(0.0, OnValueChanged));

    public static double GetValue(DependencyObject d) => (double)d.GetValue(ValueProperty);
    public static void SetValue(DependencyObject d, double value) => d.SetValue(ValueProperty, value);

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is RangeBase progressBar)
        {
            var anim = new DoubleAnimation
            {
                To = (double)e.NewValue,
                Duration = TimeSpan.FromMilliseconds(150)
                // Removed EasingFunction for a more direct, less "soft" movement
            };
            progressBar.BeginAnimation(RangeBase.ValueProperty, anim);
        }
    }
}
