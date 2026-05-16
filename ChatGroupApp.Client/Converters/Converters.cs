using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace ChatGroupApp.Client.Converters;

/// <summary>true (my message) → Right; false → Left</summary>
[ValueConversion(typeof(bool), typeof(HorizontalAlignment))]
public class BoolToAlignmentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>true → my-bubble color; false → other-bubble color</summary>
[ValueConversion(typeof(bool), typeof(Brush))]
public class BoolToBubbleColorConverter : IValueConverter
{
    private static readonly Brush MyBrush    = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7C3AED"));
    private static readonly Brush OtherBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D3F"));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? MyBrush : OtherBrush;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>true → White; false → #CBD5E1</summary>
[ValueConversion(typeof(bool), typeof(Brush))]
public class BoolToTextColorConverter : IValueConverter
{
    private static readonly Brush WhiteBrush = Brushes.White;
    private static readonly Brush GrayBrush  = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CBD5E1"));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? WhiteBrush : GrayBrush;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>BoolToVisibility: true → Visible, false → Collapsed</summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Inverted BoolToVisibility</summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
