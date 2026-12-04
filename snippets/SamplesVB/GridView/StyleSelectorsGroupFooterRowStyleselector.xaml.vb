Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsGroupFooterRowStyleselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-style-selectors-group-footer-row-styleselector-example_1_the_groupfooterrowstyleselector_class-vb
    Public Class GroupFooterRowStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim group = TryCast(item, QueryableCollectionViewGroup)

            If group IsNot Nothing Then
                If group.ItemCount > 1 Then
                    Return BigGroupStyle
                Else
                    Return SmallGroupStyle
                End If
            End If

            Return Nothing
        End Function

        Public Property BigGroupStyle As Style
        Public Property SmallGroupStyle As Style
    End Class
    ' << radgridview-style-selectors-group-footer-row-styleselector-example_1_the_groupfooterrowstyleselector_class-vb
End Namespace
