Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private colorPicker As RadColorPicker

        Private Sub SetSelectedColor()
            ' >> radcolorpicker-getting-started-example_2-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.SelectedColor = Colors.Red
            ' << radcolorpicker-getting-started-example_2-vb
        End Sub

        Private Sub SubscribeToSelectedColorChanged()
            ' >> radcolorpicker-getting-started-example_3-vb
            AddHandler colorPicker.SelectedColorChanged, AddressOf RadColorPicker_SelectedColorChanged1
        End Sub

        Private Sub RadColorPicker_SelectedColorChanged1(sender As Object, e As EventArgs)
            Dim picker = TryCast(sender, RadColorPicker)
            Dim selectedColor = picker.SelectedColor
        End Sub
        ' << radcolorpicker-getting-started-example_3-vb

        Private Sub SetMainPalette()
            ' >> radcolorpicker-getting-started-example_4-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.MainPalette = ColorPreset.Grayscale
            ' << radcolorpicker-getting-started-example_4-vb
        End Sub

        Private Sub SetHeaderPalette()
            ' >> radcolorpicker-getting-started-example_7-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.HeaderPalette = ColorPreset.Office
            ' << radcolorpicker-getting-started-example_7-vb
        End Sub

        Private Sub SetStandardPalette()
            ' >> radcolorpicker-getting-started-example_9-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.StandardPalette = ColorPreset.Standard
            ' << radcolorpicker-getting-started-example_9-vb
        End Sub

        Private Sub SetStandardPaletteItemsSource()
            ' >> radcolorpicker-getting-started-example_11-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.StandardPaletteVisibility = Visibility.Visible
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorPicker.StandardPaletteItemsSource = colors
            ' << radcolorpicker-getting-started-example_11-vb
        End Sub

        Private Sub SetHeaderPaletteItemsSource()
            ' >> radcolorpicker-getting-started-example_13-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            colorPicker.HeaderPaletteVisibility = Visibility.Visible
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorPicker.HeaderPaletteItemsSource = colors
            ' << radcolorpicker-getting-started-example_13-vb
        End Sub

        Private Sub SetMainPaletteItemsSource()
            ' >> radcolorpicker-getting-started-example_15-vb
            Dim colorPicker As RadColorPicker = New RadColorPicker()
            Dim colors As Collection(Of Color) = New Collection(Of Color)()
            colors.Add(Media.Colors.Red)
            colors.Add(Media.Colors.Green)
            colors.Add(Media.Colors.Blue)
            colorPicker.MainPaletteItemsSource = colors
            ' << radcolorpicker-getting-started-example_15-vb
        End Sub
    End Class
End Namespace
