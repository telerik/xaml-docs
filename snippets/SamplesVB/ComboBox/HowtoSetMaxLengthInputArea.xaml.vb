Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class HowtoSetMaxLengthInputArea
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcombobox-howto-set-max-length-input-area-block_5-vb
        Public Class EditableComboBox
            Public Shared ReadOnly MaxLengthProperty As DependencyProperty = DependencyProperty.RegisterAttached("MaxLength", GetType(Integer), GetType(EditableComboBox), New PropertyMetadata(AddressOf OnMaxLengthChanged))

            Public Shared Function GetMaxLength(obj As DependencyObject) As Integer
                Return obj.GetValue(MaxLengthProperty)
            End Function

            Public Shared Sub SetMaxLength(obj As DependencyObject, value As Integer)
                obj.SetValue(MaxLengthProperty, value)
            End Sub

            Private Shared Sub OnMaxLengthChanged(obj As DependencyObject, e As DependencyPropertyChangedEventArgs)
            End Sub
        End Class
        ' << radcombobox-howto-set-max-length-input-area-block_5-vb


    End Class
    ' >> radcombobox-howto-set-max-length-input-area-block_6-vb
    Public Partial Class EditableComboBox
        Public Shared ReadOnly MaxLengthProperty As DependencyProperty = DependencyProperty.RegisterAttached("MaxLength", GetType(Integer), GetType(EditableComboBox), New PropertyMetadata(AddressOf OnMaxLengthChanged))

        Public Shared Function GetMaxLength(obj As DependencyObject) As Integer
            Return obj.GetValue(MaxLengthProperty)
        End Function

        Public Shared Sub SetMaxLength(obj As DependencyObject, value As Integer)
            obj.SetValue(MaxLengthProperty, value)
        End Sub

        Private Shared Sub OnMaxLengthChanged(obj As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim comboBox = TryCast(obj, RadComboBox)
            If comboBox Is Nothing Then Return

            comboBox.Dispatcher.BeginInvoke(CType((Sub()
                                                       Dim rootElement = TryCast(VisualTreeHelper.GetChild(comboBox, 0), FrameworkElement)
                                                       Dim textBox = CType(rootElement.FindName("PART_EditableTextBox"), TextBox)
                                                       If textBox IsNot Nothing Then textBox.SetValue(TextBox.MaxLengthProperty, e.NewValue)
                                                   End Sub), Action))
        End Sub
    End Class
    ' << radcombobox-howto-set-max-length-input-area-block_6-vb
End Namespace
