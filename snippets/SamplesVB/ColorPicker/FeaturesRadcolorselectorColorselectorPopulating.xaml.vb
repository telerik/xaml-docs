Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class FeaturesRadcolorselectorColorselectorPopulating
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetSelectedColor()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_2-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.SelectedColor = Colors.Red
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_2-vb

            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_3-vb
            AddHandler colorSelector.SelectedColorChanged, AddressOf colorSelector_SelectedColorChanged
        End Sub

        Private Sub colorSelector_SelectedColorChanged(sender As Object, e As EventArgs)
            Dim selector = TryCast(sender, RadColorSelector)
            Dim selectedColor = selector.SelectedColor
        End Sub
        ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_3-vb

        Private Sub SetMainPalette()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_5-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.MainPalette = ColorPreset.Grayscale
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_5-vb
        End Sub

        Private Sub SetHeaderPalette()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_7-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.HeaderPalette = ColorPreset.Office
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_7-vb
        End Sub

        Private Sub SetStandardPalette()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_9-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.StandardPalette = ColorPreset.Standard
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_9-vb
        End Sub

        Private Sub SetStandardPaletteItemsSource()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_11-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.StandardPaletteVisibility = Visibility.Visible
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorSelector.StandardPaletteItemsSource = colors
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_11-vb
        End Sub

        Private Sub SetHeaderPaletteItemsSource()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_13-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.HeaderPaletteVisibility = Visibility.Visible
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorSelector.HeaderPaletteItemsSource = colors
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_13-vb
        End Sub

        Private Sub SetMainPaletteItemsSource()
            ' >> radcolorpicker-features-radcolorselector-colorselector-populating-block_15-vb
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorSelector.MainPaletteItemsSource = colors
            ' << radcolorpicker-features-radcolorselector-colorselector-populating-block_15-vb
        End Sub
    End Class
End Namespace
