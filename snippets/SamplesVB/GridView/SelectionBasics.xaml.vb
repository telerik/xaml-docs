Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SelectionBasics
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-selection-basics-example_1_set_the_canuserselect_property_in_code_behind-vb
            Me.radGridView.CanUserSelect = False
            ' << radgridview-selection-basics-example_1_set_the_canuserselect_property_in_code_behind-vb
        End Sub
    End Class
End Namespace
