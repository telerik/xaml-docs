Imports Telerik.Windows.Controls.Docking
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesRetainPaneSize
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetRetainPaneSizeMode()
            ' >> raddocking-features-retain-pane-size-block_2-vb
            Me.radDocking.RetainPaneSizeMode = RetainSizeMode.Floating
            ' << raddocking-features-retain-pane-size-block_2-vb
        End Sub
    End Class
End Namespace
