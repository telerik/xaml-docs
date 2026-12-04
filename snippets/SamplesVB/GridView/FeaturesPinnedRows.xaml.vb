Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesPinnedRows
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-pinned-rows-example_1_setting_the_pinnedrowsposition_property-vb
            radGridView.PinnedRowsPosition = GridViewPinnedRowsPosition.Top
            ' << radgridview-features-pinned-rows-example_1_setting_the_pinnedrowsposition_property-vb

            ' >> radgridview-features-pinned-rows-example_3_using_the_togglepinnedrowstate_command-vb
            Dim togglePinnedStateCommand = TryCast(RadGridViewCommands.TogglePinnedRowState, RoutedUICommand)
            togglePinnedStateCommand.Execute(radGridView.Items(0), radGridView)
            ' << radgridview-features-pinned-rows-example_3_using_the_togglepinnedrowstate_command-vb
        End Sub


    End Class
End Namespace
