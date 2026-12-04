Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Data.DataFilter
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatafilter-events-example_1_cancel_the_creation_of_a_property_definition-vb
        Private Sub radDataFilter_AutoGeneratingItemPropertyDefinition(sender As Object, e As DataFilterAutoGeneratingItemPropertyDefinitionEventArgs)
            If e.ItemPropertyDefinition.PropertyType Is GetType(String) Then
                e.Cancel = True
            End If
        End Sub
        ' << raddatafilter-events-example_1_cancel_the_creation_of_a_property_definition-vb

        ' >> raddatafilter-events-example_2_configure_the_generated_editor-vb
        Private Sub radDataFilter_EditorCreated(sender As Object, e As EditorCreatedEventArgs)
            Select Case e.ItemPropertyDefinition.PropertyName
                Case "Title"
                    CType(e.Editor, RadComboBox).ItemsSource = GetTitles()
            End Select
        End Sub
        ' << raddatafilter-events-example_2_configure_the_generated_editor-vb
        Public Function GetTitles() As List(Of String)
            Return New List(Of String)() From {
                "Mr.",
                "Mrs.",
                "Ms.",
                "Dr."
            }
        End Function
        ' >> raddatafilter-events-example_3_configure_the_filter_operators-vb
        Private Sub radDataFilter_FilterOperatorsLoading(sender As Object, e As FilterOperatorsLoadingEventArgs)
            If e.ItemPropertyDefinition.PropertyType Is GetType(Integer) Then
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNull)
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotNull)
                e.DefaultOperator = Telerik.Windows.Data.FilterOperator.IsGreaterThanOrEqualTo
            End If
        End Sub
        ' << raddatafilter-events-example_3_configure_the_filter_operators-vb
    End Class
End Namespace
