Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class ThemingOverview
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class StylingPaneHeader
        Inherits Window
        Private radDocking As RadDocking = New RadDocking()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddocking-theming-overview-block_1-vb
        Public Sub New()
            InitializeComponent()
            Call StyleManager.SetTheme(radDocking, New Theme())
        End Sub
        ' << raddocking-theming-overview-block_1-vb
    End Class

    Public Class StylingPaneHeader1
        Inherits Window
        Private radDocking As RadDocking = New RadDocking()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddocking-theming-overview-block_3-vb
        Public Sub New()
            InitializeComponent()
            Call StyleManager.SetTheme(radDocking, New RadDockingTheme())
        End Sub
        ' << raddocking-theming-overview-block_3-vb
    End Class
End Namespace
