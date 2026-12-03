Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoFilterDateValue
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-filter-date-value-example_1_change_the_inputmode_of_the_raddatetimepicker_filter_editor_to_datetimepicker-vb
        Private Sub GridView_FieldFilterEditorCreated(sender As Object, e As Telerik.Windows.Controls.GridView.EditorCreatedEventArgs)
            If Equals(e.Column.UniqueName, "HireDate") Then
                Dim picker As RadDateTimePicker = TryCast(e.Editor, RadDateTimePicker)
                If picker IsNot Nothing Then
                    picker.InputMode = InputMode.DateTimePicker
                End If
            End If
        End Sub
        ' << radgridview-filtering-how-to-howto-filter-date-value-example_1_change_the_inputmode_of_the_raddatetimepicker_filter_editor_to_datetimepicker-vb
    End Class
End Namespace
