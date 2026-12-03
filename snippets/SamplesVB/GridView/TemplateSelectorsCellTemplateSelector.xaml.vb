Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TemplateSelectorsCellTemplateSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-template-selectors-cell-template-selector-block_1-vb
    Public Class MyCellTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return bigStadium
                Else
                    Return smallStadium
                End If
            End If
            Return Nothing
        End Function
        Public Property bigStadium As DataTemplate
        Public Property smallStadium As DataTemplate
    End Class
    ' << radgridview-template-selectors-cell-template-selector-block_1-vb
End Namespace
