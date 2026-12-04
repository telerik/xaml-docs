Imports System.Data

Namespace WpfApplication.SamplesCS.Carousel
    Public Class ExamplesDB
        Public Function GetCustomersView() As DataView
            Dim table As DataTable = New DataTable()
            Return table.DefaultView
        End Function
    End Class
End Namespace
