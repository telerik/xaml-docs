Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ColorEditor

Namespace WpfApplication.SamplesCS.ColorEditor
    Public Partial Class FeaturesActivesections
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private colorEditor As RadColorEditor

        Private Sub Block2()
            ' >> radcoloreditor-features-activesections-block_2-vb
            colorEditor.ActiveSections = ActiveSectionTypes.HueSaturationPad Or ActiveSectionTypes.LuminancePad Or ActiveSectionTypes.ColorModesPanel
            ' << radcoloreditor-features-activesections-block_2-vb
        End Sub
    End Class
End Namespace
