Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingValidationStays
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-troubleshooting-validation-stays-example_1_clearing_user_defined_errors-vb
        Private Sub rgvTest_RowEditEnded(sender As Object, e As GridViewRowEditEndedEventArgs)
            If e.EditAction = GridViewEditAction.Cancel Then
                e.UserDefinedErrors.Clear()
            End If
        End Sub
        ' << radgridview-troubleshooting-validation-stays-example_1_clearing_user_defined_errors-vb
    End Class
End Namespace
