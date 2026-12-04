Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class LoadingTheDataservicecontext
        Inherits Window
        Private radDataServiceDataSource As RadDataServiceDataSource = New RadDataServiceDataSource()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2()
            ' >> raddataservicedatasource-loading-the-dataservicecontext-block_2-vb

            Dim serviceUri As Uri = New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute)
            Dim northwindContext As NorthwindEntities = New NorthwindEntities(serviceUri)
            radDataServiceDataSource.DataServiceContext = northwindContext
            ' << raddataservicedatasource-loading-the-dataservicecontext-block_2-vb
        End Sub
    End Class

#If NETFRAMEWORK
    // >> raddataservicedatasource-loading-the-dataservicecontext-block_1-cs
    public partial class NorthwindEntities : global::System.Data.Services.Client.DataServiceContext
    // << raddataservicedatasource-loading-the-dataservicecontext-block_1-cs
#Else
#End If
    Public Partial Class NorthwindEntities
        Inherits Microsoft.OData.Client.DataServiceContext
        Public Sub New(serviceUri As Uri)
            MyBase.New(serviceUri)
        End Sub

#If NETFRAMEWORK
        public static implicit operator Microsoft.OData.Client.DataServiceContext(NorthwindEntities entities)
        {
            return null;
        }
#End If
    End Class

    ' >> raddataservicedatasource-loading-the-dataservicecontext-block_3-vb

    Public Class MyNorthwindContext
        Inherits NorthwindEntities
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub
    End Class
    ' << raddataservicedatasource-loading-the-dataservicecontext-block_3-vb
End Namespace
