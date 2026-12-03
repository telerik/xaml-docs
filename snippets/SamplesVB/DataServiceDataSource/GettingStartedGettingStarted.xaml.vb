Imports Telerik.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class ProductsContext
        Inherits Global.System.Data.Services.Client.DataServiceContext
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub
    End Class
End Namespace
