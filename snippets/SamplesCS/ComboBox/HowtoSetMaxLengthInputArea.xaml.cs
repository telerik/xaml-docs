using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class HowtoSetMaxLengthInputArea : Window
    {
        public HowtoSetMaxLengthInputArea()
        {
            this.InitializeComponent();
        }

        // >> radcombobox-howto-set-max-length-input-area-block_5-cs
        public class EditableComboBox
        {
            public static readonly DependencyProperty MaxLengthProperty =
                DependencyProperty.RegisterAttached("MaxLength", typeof(int), typeof(EditableComboBox), new PropertyMetadata(OnMaxLengthChanged));

            public static int GetMaxLength(DependencyObject obj)
            {
                return (int)obj.GetValue(MaxLengthProperty);
            }

            public static void SetMaxLength(DependencyObject obj, int value)
            {
                obj.SetValue(MaxLengthProperty, value);
            }

            private static void OnMaxLengthChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
            {
            }
        }
        // << radcombobox-howto-set-max-length-input-area-block_5-cs


    }
    // >> radcombobox-howto-set-max-length-input-area-block_6-cs
    public partial class EditableComboBox
    {
        public static readonly DependencyProperty MaxLengthProperty =
            DependencyProperty.RegisterAttached("MaxLength", typeof(int), typeof(EditableComboBox), new PropertyMetadata(OnMaxLengthChanged));

        public static int GetMaxLength(DependencyObject obj)
        {
            return (int)obj.GetValue(MaxLengthProperty);
        }

        public static void SetMaxLength(DependencyObject obj, int value)
        {
            obj.SetValue(MaxLengthProperty, value);
        }

        private static void OnMaxLengthChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            var comboBox = obj as Telerik.Windows.Controls.RadComboBox;
            if (comboBox == null)
                return;

            comboBox.Dispatcher.BeginInvoke((Action)(() =>
            {
                var rootElement = VisualTreeHelper.GetChild(comboBox, 0) as FrameworkElement;
                TextBox textBox = (TextBox)rootElement.FindName("PART_EditableTextBox");
                if (textBox != null)
                    textBox.SetValue(TextBox.MaxLengthProperty, e.NewValue);
            }));
        }
    }
    // << radcombobox-howto-set-max-length-input-area-block_6-cs
}