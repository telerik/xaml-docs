Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class HowtoHowToChangeThePositionOfTheTabStripOfRadtabcontrol
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-howto-how-to-change-the-position-of-the-tab-strip-of-radtabcontrol-block_3-vb
        Private Sub SetTabStripPlacement()
            Me.radTabControl.TabStripPlacement = Controls.Dock.Bottom
        End Sub
        ' << radtabcontrol-howto-how-to-change-the-position-of-the-tab-strip-of-radtabcontrol-block_3-vb

    End Class
End Namespace
