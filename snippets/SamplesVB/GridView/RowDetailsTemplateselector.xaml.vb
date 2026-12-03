Imports Telerik.Windows.Controls
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsTemplateselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-row-details-templateselector-example_1_custom_implementation_of_a_datatemplateselector-vb
    Public Class MyCustomRowDetailsTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As Windows.DependencyObject) As Windows.DataTemplate
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return BigStadium
                Else
                    Return SmallStadium
                End If
            End If
            Return Nothing
        End Function
        Public Property BigStadium As DataTemplate
        Public Property SmallStadium As DataTemplate
    End Class
    ' << radgridview-row-details-templateselector-example_1_custom_implementation_of_a_datatemplateselector-vb
End Namespace
