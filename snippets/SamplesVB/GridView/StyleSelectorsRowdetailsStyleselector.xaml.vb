Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsRowdetailsStyleselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-style-selectors-rowdetails-styleselector-example_1_the_conditionalstyleselector_class-vb
    Public Class ConditionalStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is Club Then
                Dim club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return BigStadiumStyle
                Else
                    Return SmallStadiumStyle
                End If
            End If

            Return MyBase.SelectStyle(item, container)
        End Function

        Public Property BigStadiumStyle As Style
        Public Property SmallStadiumStyle As Style
    End Class
    ' << radgridview-style-selectors-rowdetails-styleselector-example_1_the_conditionalstyleselector_class-vb
End Namespace
