Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class ThemingRadpaneGroup
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.ThemingRadpaneGroupExample
    Public Class App
        Private radDocking As RadDocking = New RadDocking()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddocking-theming-radpane-group-block_4-vb
        Public Sub New()
            InitializeComponent()
            Call StyleManager.SetTheme(radDocking, New RadDockingTheme())
        End Sub
        ' << raddocking-theming-radpane-group-block_4-vb
    End Class
End Namespace
