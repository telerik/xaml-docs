Imports System.Windows
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.GridView.GettingStartedBuildingHierarchicalGridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsTemplate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class MainWindow
            Private rowTemplateRadGridView As RadGridView

            ' >> radgridview-row-details-template-example_3_setting_the_itemssource_for_examples_1_and_2-vb
            Public Sub New()
                InitializeComponent()

                rowTemplateRadGridView.ItemsSource = DivisionsService.GetDivisions()
            End Sub
            ' << radgridview-row-details-template-example_3_setting_the_itemssource_for_examples_1_and_2-vb

            Public Sub InitializeComponent()
            End Sub
        End Class
    End Class
End Namespace
