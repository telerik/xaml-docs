Imports System
#If NETFRAMEWORK
using System.Data.Services.Client;
#Else
Imports Microsoft.OData.Client
#End If

Namespace WpfApplication.SamplesCS.ComboBox
    Public Class Products
        Public Property ProductName As String

        Public Property UnitPrice As Decimal
    End Class

    Public Class NorthwindEntities
        Inherits DataServiceContext
        Public Sub New(serviceRoot As Uri)
            MyBase.New(serviceRoot)
        End Sub



        Public ReadOnly Property Products As DataServiceQuery(Of Products)
            Get
                Return CreateQuery(Of Products)("Products")
            End Get
        End Property
    End Class
End Namespace
