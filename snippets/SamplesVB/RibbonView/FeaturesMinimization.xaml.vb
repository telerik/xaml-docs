Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesMinimization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-minimization-block_3-vb
            Me.radRibbonView.IsMinimizable = False
            ' << radribbonview-features-minimization-block_3-vb
        End Sub



    End Class
End Namespace
