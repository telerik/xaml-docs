Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ToolBar
    Public Partial Class HowtoUseMvvmInRadtoolbar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class


    ' >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_5-vb
    Public Class ColorPickerViewModel
        Inherits ViewModelBase
        Public Sub New()
            MainPaletteColors = New ObservableCollection(Of Color)() From {
    Color.FromArgb(255, 253, 253, 0),
    Color.FromArgb(255, 0, 253, 0),
    Color.FromArgb(255, 0, 253, 253),
    Color.FromArgb(255, 253, 0, 253),
    Color.FromArgb(255, 0, 0, 253),
    Color.FromArgb(255, 253, 0, 0),
    Color.FromArgb(255, 0, 0, 126),
    Color.FromArgb(255, 0, 126, 126),
    Color.FromArgb(255, 0, 126, 0),
    Color.FromArgb(255, 126, 0, 126),
    Color.FromArgb(255, 126, 0, 0),
    Color.FromArgb(255, 126, 126, 0),
    Color.FromArgb(255, 126, 126, 126),
    Color.FromArgb(255, 190, 190, 190),
    Color.FromArgb(255, 0, 1, 1)
}
        End Sub
        Public Property MainPaletteColors As ObservableCollection(Of Color)
    End Class

    Public Class TextBlockViewModel
        Inherits ViewModelBase
        Public Sub New(text As String)
            Me.Text = text
        End Sub

        Private textField As String
        Public Property Text As String
            Get
                Return textField
            End Get
            Set(value As String)
                If Not Equals(textField, value) Then
                    textField = value
                    OnPropertyChanged("Text")
                End If
            End Set
        End Property

    End Class
    ' << radtoolbar-howto-use-mvvm-in-radtoolbar-block_5-vb

    ' >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_8-vb
    Public Class MainViewModel
        Public Sub New()
            PopulateSampleViewModel()
        End Sub
        Public Property Items As ObservableCollection(Of ViewModelBase)

        Private Sub PopulateSampleViewModel()
            Items = New ObservableCollection(Of ViewModelBase)() From {
    New TextBlockViewModel("Foreground:"),
    New ColorPickerViewModel(),
    New TextBlockViewModel("Background:"),
    New ColorPickerViewModel(),
    New TextBlockViewModel("BorderColor:"),
    New ColorPickerViewModel()
}
        End Sub
    End Class
    ' << radtoolbar-howto-use-mvvm-in-radtoolbar-block_8-vb



    ' >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_2-vb
    Public Class ToolBarItemTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is TextBlockViewModel Then
                Return TextBlockTemplate
            ElseIf TypeOf item Is ColorPickerViewModel Then
                Return ColorPickerTemplate
            End If
            Return MyBase.SelectTemplate(item, container)
        End Function

        Public Property TextBlockTemplate As DataTemplate
        Public Property ColorPickerTemplate As DataTemplate
    End Class
    ' << radtoolbar-howto-use-mvvm-in-radtoolbar-block_2-vb
End Namespace
