Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToClosePanes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radPaneGroup As RadPaneGroup = New RadPaneGroup()

        Private Sub SetIsHidden()
            ' >> raddocking-how-to-close-panes-example_1_set_ishidden-vb
            Me.radPane.IsHidden = True
            ' << raddocking-how-to-close-panes-example_1_set_ishidden-vb
        End Sub

        Private Sub SetCloseTabsOnMouseMiddleButtonDown()
            ' >> raddocking-how-to-close-panes-example_2_set_closetabsonmousemiddlebuttondown-vb
            radPaneGroup.CloseTabsOnMouseMiddleButtonDown = True
            ' << raddocking-how-to-close-panes-example_2_set_closetabsonmousemiddlebuttondown-vb
        End Sub
    End Class
End Namespace
