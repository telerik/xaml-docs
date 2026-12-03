Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsMergedCellsStyleSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-style-selectors-merged-cells-style-selector-example_1_the_stadiumcapacitystyleselector_class-vb
    Public Class StadiumCapacityStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim cell = TryCast(item, MergedCellInfo)

            If cell IsNot Nothing Then
                If Integer.Parse(cell.Value.ToString()) > 50000 Then
                    Return BigStadiumStyle
                Else
                    Return SmallStadiumStyle
                End If
            End If

            Return Nothing
        End Function
        Public Property BigStadiumStyle As Style
        Public Property SmallStadiumStyle As Style
    End Class
    ' << radgridview-style-selectors-merged-cells-style-selector-example_1_the_stadiumcapacitystyleselector_class-vb
End Namespace
