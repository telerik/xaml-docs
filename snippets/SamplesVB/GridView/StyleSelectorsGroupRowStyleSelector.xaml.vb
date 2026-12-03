Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsGroupRowStyleSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-style-selectors-group-row-style-selector-example_1_the_grouprowstyleselector_class-vb
    Public Class GroupRowStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim group = TryCast(item, QueryableCollectionViewGroup)
            If group.ItemCount > 1 Then
                Return BigGroupStyle
            Else
                Return SmallGroupStyle
            End If
        End Function

        Public Property BigGroupStyle As Style
        Public Property SmallGroupStyle As Style
    End Class
    ' << radgridview-style-selectors-group-row-style-selector-example_1_the_grouprowstyleselector_class-vb
End Namespace
