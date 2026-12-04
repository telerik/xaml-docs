Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class FeaturesRadcolorselectorColorselectorAppearance
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetNoColorVisibility()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_2-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.NoColorVisibility = Visibility.Visible
            ' selector.NoColorVisibility= Visibility.Collapsed;
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_2-vb
        End Sub

        Private Sub SetStandardPaletteVisibility()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_4-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.StandardPaletteVisibility = Visibility.Visible
            ' selector.StandardPaletteVisibility = Visibility.Collapsed;
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_4-vb
        End Sub

        Private Sub SetHeaderPaletteVisibility()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_6-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.HeaderPaletteVisibility = Visibility.Visible
            ' selector.HeaderPaletteVisibility = Visibility.Collapsed;
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_6-vb
        End Sub

        Private Sub SetStandardPaletteHeaderText()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_8-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.StandardPaletteHeaderText = "header"
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_8-vb
        End Sub

        Private Sub SetMainPaletteHeaderText()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_10-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.MainPaletteHeaderText = "header"
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_10-vb
        End Sub

        Private Sub SetNoColorText()
            ' >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_12-vb
            Dim selector As RadColorSelector = New RadColorSelector()
            selector.NoColorText = "No Color Text"
            ' << radcolorpicker-features-radcolorselector-colorselector-appearance-block_12-vb
        End Sub
    End Class
End Namespace
