Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsExternalRowDetails
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-row-details-external-row-details-example_2_setting_the_detailsprovider-vb
            Me.ExternalPresenter.DetailsProvider = Me.radGridView.RowDetailsProvider
            ' << radgridview-row-details-external-row-details-example_2_setting_the_detailsprovider-vb
        End Sub
    End Class
End Namespace
