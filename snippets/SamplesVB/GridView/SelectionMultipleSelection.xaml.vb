Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SelectionMultipleSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-selection-multiple-selection-example_1_set_selectionmode-vb
            Me.radGridView.SelectionMode = Controls.SelectionMode.Extended
            ' << radgridview-selection-multiple-selection-example_1_set_selectionmode-vb

            ' >> radgridview-selection-multiple-selection-example_2_use_the_selecteditems_property-vb
            Me.listBoxSelectedItems.ItemsSource = Me.radGridView.SelectedItems
            ' << radgridview-selection-multiple-selection-example_2_use_the_selecteditems_property-vb
        End Sub
    End Class
End Namespace
