Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Slider
    Public Partial Class Declaration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radslider-declaration-block_3-vb
            Dim slider As RadSlider = New RadSlider()
            slider.Maximum = 100
            slider.Minimum = 0
            slider.Value = 5
            slider.SmallChange = 1
            ' << radslider-declaration-block_3-vb
        End Sub



    End Class
End Namespace
