using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class HowtoHowToMakeTheTabHeadersEditableWpf : Window
    {
        public HowtoHowToMakeTheTabHeadersEditableWpf()
        {
            this.InitializeComponent();
        }



        // >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_1-cs
        public class EditableTabHeaderControl : ContentControl
        {
            static EditableTabHeaderControl()
            {
                DefaultStyleKeyProperty.OverrideMetadata(typeof(EditableTabHeaderControl), new FrameworkPropertyMetadata(typeof(EditableTabHeaderControl)));
            }
        }
        // << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_1-cs

        // >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_7-cs


        public void SetDataSource()
        {
            radTabControl.ItemsSource = Enumerable.Range(1, 5).Select(num =>
            new TabItemModel()
            {
                Name = String.Format("Header {0}", num),
                Content = String.Format("Content {0}", num)
            });
        }

        public class TabItemModel : ViewModelBase
        {
            private String name;
            private String content;
            public String Name
            {
                get
                {
                    return this.name;
                }
                set
                {
                    if (this.name != value)
                    {
                        this.name = value;
                        OnPropertyChanged("Name");
                    }
                }
            }
            public String Content
            {
                get
                {
                    return this.content;
                }
                set
                {
                    if (this.content != value)
                    {
                        this.content = value;
                        OnPropertyChanged("Content");
                    }
                }
            }
        }
        // << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_7-cs

    }
    // >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_4-cs
    [TemplatePart(Name = "PART_EditArea", Type = typeof(TextBox))]
    public class EditableTabHeaderControl : ContentControl
    {
        static EditableTabHeaderControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(EditableTabHeaderControl), new FrameworkPropertyMetadata(typeof(EditableTabHeaderControl)));
        }
        private TextBox textBox;
        public static DependencyProperty IsInEditModeProperty =
         DependencyProperty.Register("IsInEditMode", typeof(Boolean), typeof(EditableTabHeaderControl));
        public bool IsInEditMode
        {
            get
            {
                return (bool)this.GetValue(IsInEditModeProperty);
            }
            set
            {
                this.SetValue(IsInEditModeProperty, value);
            }
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            this.textBox = this.Template.FindName("PART_EditArea", this) as TextBox;
            this.textBox.LostFocus += new RoutedEventHandler(textBox_LostFocus);
            this.MouseDoubleClick += new MouseButtonEventHandler(EditableTabHeaderControl_MouseDoubleClick);
        }
        private void textBox_LostFocus(object sender, RoutedEventArgs e)
        {
            this.IsInEditMode = false;
        }
        private void EditableTabHeaderControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.IsInEditMode = true;
            }
        }
    }
    // << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_4-cs


}