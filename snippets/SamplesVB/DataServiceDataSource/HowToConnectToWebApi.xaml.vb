Imports Telerik.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Class Container
        Inherits Global.System.Data.Services.Client.DataServiceContext
        Public Sub New(serviceRoot As Uri)
            MyBase.New(serviceRoot)
        End Sub
    End Class

    Public Partial Class HowToConnectToWebApi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataservicedatasource-how-to-connect-to-web-api-example_3_submit_changes_made_in_the_radgridview_control-vb
        Private Sub RadGridView_RowEditEnded(sender As Object, e As Telerik.Windows.Controls.GridViewRowEditEndedEventArgs)
            productsDataSource.SubmitChanges()
        End Sub

        Private Sub RadGridView_Deleted(sender As Object, e As Telerik.Windows.Controls.GridViewDeletedEventArgs)
            productsDataSource.SubmitChanges()
        End Sub
        ' << raddataservicedatasource-how-to-connect-to-web-api-example_3_submit_changes_made_in_the_radgridview_control-vb
    End Class

    ' >> raddataservicedatasource-how-to-connect-to-web-api-example_1_the_service_proxy_class-vb
    Public Class ODataContext
        Inherits Container
        Public Sub New()
            MyBase.New(New Uri("http://localhost:21900/odata", UriKind.Absolute))

        End Sub
    End Class
    ' << raddataservicedatasource-how-to-connect-to-web-api-example_1_the_service_proxy_class-vb
End Namespace
