
Imports System.Windows
Imports Telerik.Windows.Controls.Data

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class ValidationUseValidationsummaryOutsideRaddataform
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataform-validation-use-validationsummary-outside-raddataform-example_2_handling_radgridview_s_rowvalidating_event-vb
        Private Sub RadGridView_RowValidating(sender As Object, e As Telerik.Windows.Controls.GridViewRowValidatingEventArgs)
            Me.ValidationSummary.Errors.Clear()

            Dim club = TryCast(e.Row.DataContext, Club)
            If String.IsNullOrEmpty(club.Name) OrElse club.Name.Length < 5 Then
                Me.ValidationSummary.Errors.Add(New ErrorInfo() With {
    .SourceFieldDisplayName = "Name",
    .ErrorContent = "Name is required and must be at least five characters!"
})
                e.IsValid = False
            End If

            If club.StadiumCapacity < 0 Then
                Me.ValidationSummary.Errors.Add(New ErrorInfo() With {
    .SourceFieldDisplayName = "StadiumCapacity",
    .ErrorContent = "StadiumCapacity must be positive!"
})
                e.IsValid = False
            End If
        End Sub
        ' << raddataform-validation-use-validationsummary-outside-raddataform-example_2_handling_radgridview_s_rowvalidating_event-vb
    End Class
    Friend Class Club
        Public Property Name As String
        Public Property StadiumCapacity As Integer
    End Class

End Namespace
