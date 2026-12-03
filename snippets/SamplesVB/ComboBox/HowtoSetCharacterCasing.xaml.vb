Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports System.Windows.Threading

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class HowtoSetCharacterCasing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

#If False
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
#End If

    ' >> radcombobox-howto-set-character-casing-block_2-vb
    Public Partial Class EditableComboBox
        Public Shared Function GetCharacterCasing(obj As DependencyObject) As Integer
            Return obj.GetValue(CharacterCasingProperty)
        End Function
        Public Shared Sub SetCharacterCasing(obj As DependencyObject, value As Integer)
            obj.SetValue(CharacterCasingProperty, value)
        End Sub
        Public Shared ReadOnly CharacterCasingProperty As DependencyProperty = DependencyProperty.RegisterAttached("CharacterCasing", GetType(Integer), GetType(EditableComboBox), New UIPropertyMetadata(AddressOf OnCharacterCasingChanged))
        Private Shared Sub OnCharacterCasingChanged(obj As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim comboBox = TryCast(obj, RadComboBox)
            If comboBox Is Nothing Then
                Return
            End If
            comboBox.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, CType(Function()
                                                                                 Dim childrenCount = VisualTreeHelper.GetChildrenCount(comboBox)
                                                                                 If childrenCount > 0 Then
                                                                                     Dim rootElement = TryCast(VisualTreeHelper.GetChild(comboBox, 0), FrameworkElement)
                                                                                     Dim textBox = CType(rootElement.FindName("PART_EditableTextBox"), TextBox)
                                                                                     If textBox IsNot Nothing Then textBox.SetValue(TextBox.CharacterCasingProperty, CType(e.NewValue, CharacterCasing))
                                                                                 End If
                                                                                 Return Nothing
                                                                             End Function, DispatcherOperationCallback), Nothing)
        End Sub

        Public Shared Function GetCharacterCasingProperty(obj As DependencyObject) As Integer
            Return obj.GetValue(CharacterCasingPropertyProperty)
        End Function
        Public Shared Sub SetCharacterCasingProperty(obj As DependencyObject, value As Integer)
            obj.SetValue(CharacterCasingPropertyProperty, value)
        End Sub
        Public Shared ReadOnly CharacterCasingPropertyProperty As DependencyProperty = DependencyProperty.RegisterAttached("CharacterCasingProperty", GetType(Integer), GetType(EditableComboBox), New UIPropertyMetadata(0))
    End Class
    ' << radcombobox-howto-set-character-casing-block_2-vb
End Namespace
