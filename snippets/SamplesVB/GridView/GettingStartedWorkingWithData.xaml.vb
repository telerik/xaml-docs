Imports System.Windows
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.DataFilter

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GettingStartedWorkingWithData
        Inherits Window
        Private gridView As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-getting-started-working-with-data-example_1_setting_radgridview_s_itemssource-vb
            gridView.ItemsSource = GetData()
            ' << radgridview-getting-started-working-with-data-example_1_setting_radgridview_s_itemssource-vb
        End Sub
    End Class
End Namespace
