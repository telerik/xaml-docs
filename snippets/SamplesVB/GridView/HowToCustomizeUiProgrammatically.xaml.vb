Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Class GridViewExpandableRow
        Inherits GridViewRow
    End Class

    Public Partial Class HowToCustomizeUiProgrammatically
        Inherits Window
        Private RadGridView1 As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-how-to-customize-ui-programmatically-block_10-vb

            Dim rows = RadGridView1.ChildrenOfType(Of GridViewRow)().Where(Function(r) r.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Content.ToString(), "ALFKI") OrElse Equals(c.Content.ToString(), "AROUT")).Any()).ToList()
            rows.ForEach(Sub(r) r.Background = Brushes.Red)
            ' << radgridview-how-to-customize-ui-programmatically-block_10-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_11-vb
            Dim expandableRow = RadGridView1.ChildrenOfType(Of GridViewExpandableRow)().First()
            expandableRow.IsExpanded = True
            ' << radgridview-how-to-customize-ui-programmatically-block_11-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_12-vb

            Dim groupHeader = RadGridView1.ChildrenOfType(Of GridViewGroupRow)().First()
            Enumerable.First(groupHeader.ChildrenOfType(Of Controls.Expander)()).IsExpanded = False
            ' << radgridview-how-to-customize-ui-programmatically-block_12-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_13-vb

            Dim unitPriceCells = RadGridView1.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Column.UniqueName, "UnitPrice")).ToList()
            unitPriceCells.ForEach(Sub(c) c.Background = Brushes.Orange)
            ' << radgridview-how-to-customize-ui-programmatically-block_13-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_14-vb
            Dim headerRow = RadGridView1.ChildrenOfType(Of GridViewHeaderRow)().First()
            headerRow.Height = 100
            ' << radgridview-how-to-customize-ui-programmatically-block_14-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_15-vb

            Dim cells = RadGridView1.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Column.UniqueName, "Test")).ToList()
            cells.ForEach(Sub(c) Enumerable.First(c.ChildrenOfType(Of CheckBox)()).IsChecked = True)
            ' << radgridview-how-to-customize-ui-programmatically-block_15-vb
        End Sub

        Public Sub DummyMethod1()
            ' >> radgridview-how-to-customize-ui-programmatically-block_1-vb
            Dim rows = RadGridView1.ChildrenOfType(Of GridViewRow)()
            ' << radgridview-how-to-customize-ui-programmatically-block_1-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_2-vb
            Dim cells = RadGridView1.ChildrenOfType(Of GridViewCell)()
            ' << radgridview-how-to-customize-ui-programmatically-block_2-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_3-vb
            Dim headerCells = RadGridView1.ChildrenOfType(Of GridViewHeaderCell)()
            ' << radgridview-how-to-customize-ui-programmatically-block_3-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_4-vb
            Dim newRow = RadGridView1.ChildrenOfType(Of GridViewNewRow)().First()
            newRow.Visibility = Visibility.Visible
            ' << radgridview-how-to-customize-ui-programmatically-block_4-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_5-vb
            Dim verticalScrollBar = RadGridView1.ChildrenOfType(Of ScrollBar)().Where(Function(s) s.Orientation = Orientation.Vertical).First()
            verticalScrollBar.Value = verticalScrollBar.Maximum
            ' << radgridview-how-to-customize-ui-programmatically-block_5-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_6-vb

            Dim row = RadGridView1.ChildrenOfType(Of GridViewRow)().Where(Function(r) r.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Content.ToString(), "ALFKI")).Any()).First()
            row.IsSelected = True
            ' << radgridview-how-to-customize-ui-programmatically-block_6-vb

            ' >> radgridview-how-to-customize-ui-programmatically-block_7-vb

            Dim cell = RadGridView1.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Content.ToString(), "ALFKI")).First()
            cell.Content = "Changed!"
            ' << radgridview-how-to-customize-ui-programmatically-block_7-vb            
        End Sub

        Public Sub DummyMethod2()
            ' >> radgridview-how-to-customize-ui-programmatically-block_8-vb
            Dim cell = RadGridView1.ChildrenOfType(Of GridViewCell)().Where(Function(c) Equals(c.Content.ToString(), "ALFKI")).First()
            cell.IsInEditMode = True
            ' << radgridview-how-to-customize-ui-programmatically-block_8-vb
        End Sub

        ' >> radgridview-how-to-customize-ui-programmatically-block_9-vb

        Private Sub Window1_Loaded(sender As Object, e As RoutedEventArgs)
            Dim verticalScrollBar = RadGridView1.ChildrenOfType(Of ScrollBar)().Where(Function(s) s.Orientation = Orientation.Vertical).First()
            AddHandler verticalScrollBar.SizeChanged, New SizeChangedEventHandler(AddressOf verticalScrollBar_SizeChanged)
            AddHandler verticalScrollBar.Scroll, New ScrollEventHandler(AddressOf verticalScrollBar_Scroll)
        End Sub

        Private Sub verticalScrollBar_SizeChanged(sender As Object, e As SizeChangedEventArgs)
            Dim visibleRowsCount = RadGridView1.ChildrenOfType(Of GridViewRow)().Where(Function(r) r.Visibility = Visibility.Visible).Count()
        End Sub

        Private Sub verticalScrollBar_Scroll(sender As Object, e As ScrollEventArgs)
            Dim visibleRowsCount = RadGridView1.ChildrenOfType(Of GridViewRow)().Where(Function(r) r.Visibility = Visibility.Visible).Count()
        End Sub
        ' << radgridview-how-to-customize-ui-programmatically-block_9-vb


    End Class
End Namespace
