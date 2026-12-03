Imports System.Windows.Controls

Namespace NorthwindExplorer
    Public Partial Class MainPage
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

#If NETFRAMEWORK
    public class MyNorthwindContext : global::System.Data.Services.Client.DataServiceContext
#Else
#End If
    Public Class MyNorthwindContext
        Inherits Microsoft.OData.Client.DataServiceContext
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub
    End Class
End Namespace
