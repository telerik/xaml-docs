Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class ThemingRadsplitcontainer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.ThemingRadsplitcontainerExample
    Public Class App
        Private radDocking As RadDocking = New RadDocking()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddocking-theming-radsplitcontainer-block_4-vb
        Public Sub New()
            InitializeComponent()
            Call StyleManager.SetTheme(radDocking, New RadDockingTheme())
        End Sub
        ' << raddocking-theming-radsplitcontainer-block_4-vb
    End Class
End Namespace
