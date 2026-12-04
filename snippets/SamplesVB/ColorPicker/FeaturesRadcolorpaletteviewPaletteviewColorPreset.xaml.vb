Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class FeaturesRadcolorpaletteviewPaletteviewColorPreset
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_1-vb
        Public Enum ColorPreset
            None
            [Default]
            Standard
            Grayscale
            Web216
            ReallyWebSafe
            ' MS word named presets below
            Office
            Apex
            Aspect
            Civic
            Concourse
            Equity
            Flow
            Foundry
            Median
            Metro
            [Module]
            Opulent
            Oriel
            Origin
            Paper
            Solstice
            Technic
            Trek
            Urban
            Verve
        End Enum
        ' << radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_1-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Class FeaturesRadcolorpaletteviewPaletteviewColorPresetExample3
        Private Sub SetPalettePresets()
            ' >> radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_3-vb
            Dim colorPaletteView As RadColorPaletteView = New RadColorPaletteView()
            colorPaletteView.Palette = ColorPreset.Office
            Dim colorSelector As RadColorSelector = New RadColorSelector()
            colorSelector.MainPalette = ColorPreset.Office
            ' << radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_3-vb
        End Sub
    End Class
End Namespace
