Imports System.Windows
Imports Telerik.Windows.Controls.LayoutControl

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radlayoutcontrol-events-example_1_setting_allowed_actions-vb
        Private Sub LayoutControl_SelectionChanged(sender As Object, e As LayoutControlSelectionChangedEventArgs)
            e.AllowedActions = LayoutControlAllowedActions.None
        End Sub
        ' << radlayoutcontrol-events-example_1_setting_allowed_actions-vb
    End Class
End Namespace
