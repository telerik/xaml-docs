Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class DataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radcolorpicker-data-binding-defining_the_view_model-vb
    Public Class MainViewModel
        Inherits ViewModelBase
        Private Shared r As Random = New Random(0)
        Private selectedColorField As Color

        Public Property SelectedColor As Color
            Get
                Return selectedColorField
            End Get
            Set(value As Color)
                selectedColorField = value
                MyBase.OnPropertyChanged("SelectedColor")
            End Set
        End Property

        Public Property MainPaletteColors As ObservableCollection(Of Color)
        Public Property HeaderPaletteColors As ObservableCollection(Of Color)
        Public Property StandardPaletteColors As ObservableCollection(Of Color)

        Public Sub New()
            MainPaletteColors = New ObservableCollection(Of Color)()
            For i = 0 To 49
                MainPaletteColors.Add(GetRandomColor())
            Next

            HeaderPaletteColors = New ObservableCollection(Of Color)()
            For i = 0 To 9
                HeaderPaletteColors.Add(GetRandomColor())
            Next

            StandardPaletteColors = New ObservableCollection(Of Color)()
            For i = 0 To 9
                StandardPaletteColors.Add(GetRandomColor())
            Next

            SelectedColor = MainPaletteColors(10)
        End Sub

        Private Shared Function GetRandomColor() As Color
            Return Color.FromRgb(r.Next(1, 255), r.Next(1, 255), r.Next(1, 233))
        End Function
    End Class
    ' << radcolorpicker-data-binding-defining_the_view_model-vb

    Public Class MainWindow
        Private DataContext As Object

        Private Sub InitializeComponent()
        End Sub

        ' >> radcolorpicker-data-binding-setting_up_the_data_context-vb
        Public Sub New()
            InitializeComponent()
            DataContext = New MainViewModel()
        End Sub
        ' << radcolorpicker-data-binding-setting_up_the_data_context-vb
    End Class
End Namespace
