using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingStylingCustomHeader : Window
    {
        public TroubleshootingStylingCustomHeader()
        {
            this.InitializeComponent();
        }       
    }

    // >> radgridview-troubleshooting-styling-custom-header-example_2_the_custom_attached_behavior-cs
    public static class HeaderInheritForegroundBehavior
    {
        public static bool GetIsEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsEnabledProperty);
        }

        public static void SetIsEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsEnabledProperty, value);
        }

        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(HeaderInheritForegroundBehavior), new PropertyMetadata(OnAttachedChanged));

        private static void OnAttachedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var textBlock = d as TextBlock;
            textBlock.Loaded += (s, a) =>
            {
                var parent = textBlock.ParentOfType<ContentControl>();
                var binding = new Binding() { Source = parent, Path = new PropertyPath("Foreground") };

                textBlock.SetBinding(TextBlock.ForegroundProperty, binding);
            };
        }
    }
    // << radgridview-troubleshooting-styling-custom-header-example_2_the_custom_attached_behavior-cs
}