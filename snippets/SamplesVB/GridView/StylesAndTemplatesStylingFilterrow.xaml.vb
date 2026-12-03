Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StylesAndTemplatesStylingFilterrow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-styles-and-templates-styling-filterrow-example_3_setting_a_background_for_the_filtering_row_textbox-vb
        Private Sub clubsGrid_FieldFilterEditorCreated(sender As Object, e As EditorCreatedEventArgs)
            If Equals(e.Column.UniqueName, "StadiumCapacity") Then
                Dim txtBox As TextBox = TryCast(e.Editor, TextBox)
                If txtBox IsNot Nothing Then
                    txtBox.Background = New SolidColorBrush(Colors.Yellow)
                End If
            End If
        End Sub
        ' << radgridview-styles-and-templates-styling-filterrow-example_3_setting_a_background_for_the_filtering_row_textbox-vb
    End Class
End Namespace
