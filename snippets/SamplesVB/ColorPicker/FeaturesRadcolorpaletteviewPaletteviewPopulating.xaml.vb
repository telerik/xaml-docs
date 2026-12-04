Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class FeaturesRadcolorpaletteviewPaletteviewPopulating
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateColorPaletteView()
            ' >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_2-vb
            Dim colorPaletteView As RadColorPaletteView = New RadColorPaletteView()
            ' << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_2-vb
        End Sub

        Private Sub SetPalette()
            ' >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_5-vb
            Dim colorPaletteView As RadColorPaletteView = New RadColorPaletteView()
            colorPaletteView.Palette = ColorPreset.Office
            ' << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_5-vb
        End Sub

        Private Sub SetItemsSource()
            ' >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_7-vb
            Dim colorPaletteView As RadColorPaletteView = New RadColorPaletteView()
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorPaletteView.ItemsSource = colors
            ' << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_7-vb
        End Sub
    End Class
End Namespace
