Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Data
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsGroupfootercellStyleselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-style-selectors-groupfootercell-styleselector-example_1_the_groupfootercellstyleselector_class-vb
    Public Class GroupFooterCellStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim cell = TryCast(container, GridViewGroupFooterCell)
            Dim footerRow = TryCast(cell.ParentRow, GridViewGroupFooterRow)
            Dim group = TryCast(footerRow.Group, QueryableCollectionViewGroup)

            If group.ItemCount > 1 Then
                Return BigGroupStyle
            Else
                Return SmallGroupStyle
            End If
        End Function

        Public Property BigGroupStyle As Style
        Public Property SmallGroupStyle As Style
    End Class
    ' << radgridview-style-selectors-groupfootercell-styleselector-example_1_the_groupfootercellstyleselector_class-vb

End Namespace
