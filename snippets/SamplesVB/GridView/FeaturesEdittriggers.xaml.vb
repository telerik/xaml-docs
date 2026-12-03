Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesEdittriggers
        Inherits Window
        Private gridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-edittriggers-setting_the_edittriggers_property_to_multiple_values_in_code-vb
            gridView.EditTriggers = GridViewEditTriggers.CellClick Or GridViewEditTriggers.F2
            ' << radgridview-features-edittriggers-setting_the_edittriggers_property_to_multiple_values_in_code-vb
        End Sub


    End Class
End Namespace
