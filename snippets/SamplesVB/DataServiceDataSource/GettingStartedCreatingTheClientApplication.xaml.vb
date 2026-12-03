Imports Telerik.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class GettingStartedCreatingTheClientApplication
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DataServiceDataSource.GettingStartedCreatingTheClientApplicationNS1
    Public Class NorthwindEntities
        Inherits Global.System.Data.Services.Client.DataServiceContext
        Public Sub New(serviceUri As Uri)
            MyBase.New(serviceUri)
        End Sub
    End Class

    ' >> raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-vb

    Public Class MyNorthwindContext
        Inherits NorthwindEntities
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub
    End Class
    ' << raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-vb
End Namespace

Namespace WpfApplication.SamplesCS.DataServiceDataSource.GettingStartedCreatingTheClientApplicationNS2
    Public Class NorthwindEntities
        Inherits Global.System.Data.Services.Client.DataServiceContext
        Public Sub New(serviceUri As Uri)
            MyBase.New(serviceUri)
        End Sub
    End Class

    ' >> raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-vb

    Public Class MyNorthwindContext
        Inherits NorthwindEntities
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub
    End Class
    ' << raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-vb
End Namespace
