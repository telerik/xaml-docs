Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HierarchicalGridviewBasicHierarchies
        Inherits Window
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-hierarchical-gridview-basic-hierarchies-example_2_defining_the_gridviewtabledefinition_programmatically-vb
            Dim td As GridViewTableDefinition = New GridViewTableDefinition()
            td.Relation = New PropertyRelation("Orders")
            ' << radgridview-hierarchical-gridview-basic-hierarchies-example_2_defining_the_gridviewtabledefinition_programmatically-vb

            ' >> radgridview-hierarchical-gridview-basic-hierarchies-example_4_adding_the_gridviewtabledefinition_to_the_childtabledefinitions_programmatically-vb
            Me.radGridView.ChildTableDefinitions.Add(td)
            ' << radgridview-hierarchical-gridview-basic-hierarchies-example_4_adding_the_gridviewtabledefinition_to_the_childtabledefinitions_programmatically-vb

            ' >> radgridview-hierarchical-gridview-basic-hierarchies-example_5_call_the_isexpanded_method_of_radgridview-vb
            Dim isExpanded = clubsGrid.IsExpanded(clubsGrid.Items(0))
            ' << radgridview-hierarchical-gridview-basic-hierarchies-example_5_call_the_isexpanded_method_of_radgridview-vb
        End Sub
    End Class

    ' >> radgridview-hierarchical-gridview-basic-hierarchies-example_6_defining_the_styleselector_for_the_expand_button-vb
    Public Class MyHierarchyExpandButtonStyleSelector
        Inherits Controls.StyleSelector
        Public Property BigStadiumStyle As Style
        Public Property SmallStadiumStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return BigStadiumStyle
                Else
                    Return SmallStadiumStyle
                End If
            End If
            Return Nothing
        End Function
    End Class
    ' << radgridview-hierarchical-gridview-basic-hierarchies-example_6_defining_the_styleselector_for_the_expand_button-vb
End Namespace
