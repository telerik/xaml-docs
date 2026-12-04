Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingMultipleColumnSorting
        Inherits Window
        Private gridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-sorting-multiple-column-sorting-setting_multiple_modifier_keys_to_the_multiplecolumnsortmodifiers_property-vb
            gridView.MultipleColumnSortModifiers = ModifierKeys.Control Or ModifierKeys.Shift
            ' << radgridview-sorting-multiple-column-sorting-setting_multiple_modifier_keys_to_the_multiplecolumnsortmodifiers_property-vb
        End Sub


    End Class
End Namespace
