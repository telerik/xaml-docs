Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class HowtoRadcolorpickedCustomTooltip
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcolorpicker-howto-radcolorpicked-custom-tooltip-block_1-vb
        Public Class ColorModel
            Inherits ViewModelBase
            Private currColor As Color
            Public Property CustomColor As Color
                Get
                    Return currColor
                End Get
                Set(value As Color)
                    If currColor <> value Then
                        currColor = value
                        OnPropertyChanged("CustomColor")
                    End If
                End Set
            End Property

            Public Property ToolTipString As String
        End Class
        ' << radcolorpicker-howto-radcolorpicked-custom-tooltip-block_1-vb

        ' >> radcolorpicker-howto-radcolorpicked-custom-tooltip-block_2-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Private mainPaletteColors As ObservableCollection(Of ColorModel)
            Private headerPaletteColors As ObservableCollection(Of ColorModel)
            Private standardPaletteColors As ObservableCollection(Of ColorModel)
        End Class
        ' << radcolorpicker-howto-radcolorpicked-custom-tooltip-block_2-vb
    End Class
End Namespace
