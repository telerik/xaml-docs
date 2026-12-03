Imports System
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.ComboBox
    Public Class GetProductsCompletedEventArgs
        Inherits EventArgs
        Public Property Result As IEnumerable(Of Products)
    End Class

    Public Class ComboBoxWcfServiceClient
        Public Event GetProductsCompleted As EventHandler(Of GetProductsCompletedEventArgs)

        Public Function GetProducts() As List(Of Products)
            Return New List(Of Products)()
        End Function

        Public Sub GetProductsAsync()
            RaiseEvent GetProductsCompleted(Me, New GetProductsCompletedEventArgs With {
                .Result = GetProducts()
            })
        End Sub
    End Class
End Namespace
