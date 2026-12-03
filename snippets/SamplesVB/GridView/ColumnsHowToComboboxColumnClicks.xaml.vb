Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToComboboxColumnClicks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-how-to-combobox-column-clicks-example_2_handling_the_preparingcellforedit_event-vb
        Private Sub GridView_PreparingCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            Dim comboBox = TryCast(e.EditingElement, RadComboBox)
            If comboBox IsNot Nothing Then
                comboBox.OpenDropDownOnFocus = True
            End If
        End Sub
        ' << radgridview-columns-how-to-combobox-column-clicks-example_2_handling_the_preparingcellforedit_event-vb

        ' >> radgridview-columns-how-to-combobox-column-clicks-example_3_handling_the_preparedcellforedit_event-vb
        Private Sub GridView_PreparedCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            Dim comboBox = TryCast(e.EditingElement, RadComboBox)
            If comboBox IsNot Nothing Then
                AddHandler comboBox.SelectionChanged, Sub(s, a)
                                                          If a.AddedItems.Count > 0 Then
                                                              TryCast(a.OriginalSource, RadComboBox).ParentOfType(Of GridViewCell)().CommitEdit()
                                                          End If
                                                      End Sub
            End If
        End Sub
        ' << radgridview-columns-how-to-combobox-column-clicks-example_3_handling_the_preparedcellforedit_event-vb
    End Class
End Namespace
