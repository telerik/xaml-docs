using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class HowtoSetCharacterCasing : Window
    {
        public HowtoSetCharacterCasing()
        {
            this.InitializeComponent();
        }
    }

#if false
        // >> radcombobox-howto-set-character-casing-block_1-cs
        public class EditableComboBox
        {
            public static int GetCharacterCasing( DependencyObject obj )
            {
                return ( int )obj.GetValue( CharacterCasingProperty );
            }
        
            public static void SetCharacterCasing( DependencyObject obj, int value )
            {
                obj.SetValue( CharacterCasingProperty, value );
            }
        
            public static readonly DependencyProperty CharacterCasingProperty =
                DependencyProperty.RegisterAttached( "CharacterCasing", typeof( int ), typeof( EditableComboBox ), new UIPropertyMetadata( OnCharacterCasingChanged ) );
        
            private static void OnCharacterCasingChanged( DependencyObject obj, DependencyPropertyChangedEventArgs e )
            {
            }
        }
        // << radcombobox-howto-set-character-casing-block_1-cs
#endif

    // >> radcombobox-howto-set-character-casing-block_2-cs
    public partial class EditableComboBox
    {
        public static int GetCharacterCasing(DependencyObject obj)
        {
            return (int)obj.GetValue(CharacterCasingProperty);
        }
        public static void SetCharacterCasing(DependencyObject obj, int value)
        {
            obj.SetValue(CharacterCasingProperty, value);
        }
        public static readonly DependencyProperty CharacterCasingProperty =
            DependencyProperty.RegisterAttached("CharacterCasing", typeof(int), typeof(EditableComboBox), new UIPropertyMetadata(OnCharacterCasingChanged));
        private static void OnCharacterCasingChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            var comboBox = obj as Telerik.Windows.Controls.RadComboBox;
            if (comboBox == null)
            {
                return;
            }
            comboBox.Dispatcher.BeginInvoke(DispatcherPriority.Loaded,
                (DispatcherOperationCallback)delegate
                {
                    var childrenCount = VisualTreeHelper.GetChildrenCount(comboBox);
                    if (childrenCount > 0)
                    {
                        var rootElement = VisualTreeHelper.GetChild(comboBox, 0) as FrameworkElement;
                        TextBox textBox = (TextBox)rootElement.FindName("PART_EditableTextBox");
                        if (textBox != null)
                            textBox.SetValue(TextBox.CharacterCasingProperty, (CharacterCasing)e.NewValue);
                    }
                    return null;
                }
                , null);
        }

        public static int GetCharacterCasingProperty(DependencyObject obj)
        {
            return (int)obj.GetValue(CharacterCasingPropertyProperty);
        }
        public static void SetCharacterCasingProperty(DependencyObject obj, int value)
        {
            obj.SetValue(CharacterCasingPropertyProperty, value);
        }
        public static readonly DependencyProperty CharacterCasingPropertyProperty =
            DependencyProperty.RegisterAttached("CharacterCasingProperty", typeof(int), typeof(EditableComboBox), new UIPropertyMetadata(0));
    }
    // << radcombobox-howto-set-character-casing-block_2-cs
}