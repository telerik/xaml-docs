Imports System.Windows
Imports System.Collections
Imports System.Linq
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class DragAndDropFeaturesDragdrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class Product
        Public Property Name As String
    End Class

    Public Class Order
        Public Property Name As String
        Public Property Quantity As Integer
    End Class

    ' >> radlistbox-drag-and-drop-features-dragdrop-block_6-vb
    Public Class ProductToOrderConverter
        Inherits DataConverter
        Public Overrides Function GetConvertToFormats() As String()
            Return New String() {GetType(Product).FullName, GetType(Order).FullName}
        End Function
        Public Overrides Function ConvertTo(data As Object, format As String) As Object
            Dim payload = CType(DataObjectHelper.GetData(data, GetType(Product), False), IEnumerable)
            If payload IsNot Nothing Then
                Return payload.OfType(Of Product)().[Select](Function(a) New Order With {
    .Name = a.Name,
    .Quantity = 1
})
            End If
            Return Nothing
        End Function
    End Class
    ' << radlistbox-drag-and-drop-features-dragdrop-block_6-vb
End Namespace
