Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Linq
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class HowtoHowToMakeTheTabHeadersEditableWpf
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_2-vb
        Public Class EditableTabHeaderControl
            Inherits ContentControl
            Shared Sub New()
                Call DefaultStyleKeyProperty.OverrideMetadata(GetType(EditableTabHeaderControl), New FrameworkPropertyMetadata(GetType(EditableTabHeaderControl)))
            End Sub
        End Class
        ' << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_2-vb

        ' >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_8-vb


        Public Sub SetDataSource()
            Me.radTabControl.ItemsSource = Enumerable.Range(1, 5).[Select](Function(num) New TabItemModel() With {
.Name = String.Format("Header {0}", num),
.Content = String.Format("Content {0}", num)
})
        End Sub

        Public Class TabItemModel
            Inherits ViewModelBase
            Private nameField As String
            Private contentField As String
            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(nameField, value) Then
                        nameField = value
                        MyBase.OnPropertyChanged("Name")
                    End If
                End Set
            End Property
            Public Property Content As String
                Get
                    Return contentField
                End Get
                Set(value As String)
                    If Not Equals(contentField, value) Then
                        contentField = value
                        MyBase.OnPropertyChanged("Content")
                    End If
                End Set
            End Property
        End Class
        ' << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_8-vb

    End Class
    ' >> radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_5-vb
    <TemplatePart(Name:="PART_EditArea", Type:=GetType(TextBox))>
    Public Class EditableTabHeaderControl
        Inherits ContentControl
        Shared Sub New()
            Call DefaultStyleKeyProperty.OverrideMetadata(GetType(EditableTabHeaderControl), New FrameworkPropertyMetadata(GetType(EditableTabHeaderControl)))
        End Sub
        Private textBox As TextBox
        Public Shared IsInEditModeProperty As DependencyProperty = DependencyProperty.Register("IsInEditMode", GetType(Boolean), GetType(EditableTabHeaderControl))
        Public Property IsInEditMode As Boolean
            Get
                Return GetValue(IsInEditModeProperty)
            End Get
            Set(value As Boolean)
                SetValue(IsInEditModeProperty, value)
            End Set
        End Property
        Public Overrides Sub OnApplyTemplate()
            MyBase.OnApplyTemplate()
            textBox = TryCast(Template.FindName("PART_EditArea", Me), TextBox)
            AddHandler textBox.LostFocus, New RoutedEventHandler(AddressOf textBox_LostFocus)
            AddHandler MouseDoubleClick, New MouseButtonEventHandler(AddressOf EditableTabHeaderControl_MouseDoubleClick)
        End Sub
        Private Sub textBox_LostFocus(sender As Object, e As RoutedEventArgs)
            IsInEditMode = False
        End Sub
        Private Sub EditableTabHeaderControl_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
            If e.LeftButton = MouseButtonState.Pressed Then
                IsInEditMode = True
            End If
        End Sub
    End Class
    ' << radtabcontrol-howto-how-to-make-the-tab-headers-editable-wpf-block_5-vb


End Namespace
