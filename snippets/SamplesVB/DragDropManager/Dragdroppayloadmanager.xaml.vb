Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class Dragdroppayloadmanager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class Customer
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Age As Integer
        End Class



        Private Sub WireDragInitializeHandler()
            ' >> dragdropmanager-dragdroppayloadmanager-block_3-vb
            Call DragDropManager.AddDragInitializeHandler(Me.ListBox1, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            ' << dragdropmanager-dragdroppayloadmanager-block_3-vb
        End Sub

        ' >> dragdropmanager-dragdroppayloadmanager-block_4-vb
        Public Class CustomerToStringConverter
            Inherits DataConverter
            Public Overrides Function ConvertTo(data As Object, format As String) As Object
                If Equals(format, GetType(String).FullName) AndAlso DataObjectHelper.GetDataPresent(data, "DragData", False) Then
                    Dim customer = TryCast(DataObjectHelper.GetData(data, "DragData", False), Customer)
                    Dim fullInfoString = "Name: " & customer.FirstName & " " & customer.LastName & ", Age: " & customer.Age.ToString()
                    Return fullInfoString
                End If

                Return Nothing
            End Function

            Public Overrides Function GetConvertToFormats() As String()
                Return New String() {GetType(String).FullName}
            End Function
        End Class
        ' << dragdropmanager-dragdroppayloadmanager-block_4-vb

        ' >> dragdropmanager-dragdroppayloadmanager-block_5-vb
        Private Sub OnDragInitialize(sender As Object, e As DragInitializeEventArgs)
            e.AllowedEffects = DragDropEffects.All
            Dim payload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(New CustomerToStringConverter())
            Dim data = CType(e.OriginalSource, FrameworkElement).DataContext
            payload.SetData("DragData", data)
            e.Data = payload
            e.Handled = True
        End Sub
        ' << dragdropmanager-dragdroppayloadmanager-block_5-vb

        Private Sub WireDropHandler()
            ' >> dragdropmanager-dragdroppayloadmanager-block_6-vb
            Call DragDropManager.AddDropHandler(Me.ListBox2, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            ' << dragdropmanager-dragdroppayloadmanager-block_6-vb
        End Sub

        ' >> dragdropmanager-dragdroppayloadmanager-block_7-vb
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, GetType(String).FullName)
            CType(TryCast(sender, RadListBox).ItemsSource, IList).Add(data)
            Telerik.Windows.DragDrop.DragDropPayloadManager.SetData(e.Data, "IsDropSuccessful", True)
            e.Handled = True
        End Sub
        ' << dragdropmanager-dragdroppayloadmanager-block_7-vb

        Private Sub WireDragDropCompletedHandler()
            ' >> dragdropmanager-dragdroppayloadmanager-block_8-vb
            Call DragDropManager.AddDragDropCompletedHandler(Me.ListBox2, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
            ' << dragdropmanager-dragdroppayloadmanager-block_8-vb
        End Sub

        ' >> dragdropmanager-dragdroppayloadmanager-block_9-vb
        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            Dim isDropSuccessful = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "IsDropSuccessful")

            If isDropSuccessful IsNot Nothing AndAlso CBool(isDropSuccessful) Then
                Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DragData")
                CType(TryCast(sender, RadListBox).ItemsSource, IList).Remove(data)
            End If

            e.Handled = True
        End Sub
        ' << dragdropmanager-dragdroppayloadmanager-block_9-vb

        Private Sub WireDragOverHandler()
            ' >> dragdropmanager-dragdroppayloadmanager-block_10-vb
            Call DragDropManager.AddDragOverHandler(Me.ListBox2, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver))
            ' << dragdropmanager-dragdroppayloadmanager-block_10-vb
        End Sub

        ' >> dragdropmanager-dragdroppayloadmanager-block_11-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim formats = Telerik.Windows.DragDrop.DragDropPayloadManager.GetFormats(e.Data, True)

            If formats.Contains(GetType(String).FullName) Then
                e.Effects = DragDropEffects.Move
            Else
                e.Effects = DragDropEffects.None
            End If

            e.Handled = True
        End Sub
        ' << dragdropmanager-dragdroppayloadmanager-block_11-vb

    End Class
    Friend Class ViewModel

    End Class
    Friend Class WrapperClass
        Public Class Customer
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Age As Integer
        End Class
        ' >> dragdropmanager-dragdroppayloadmanager-block_1-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Public Property ItemsSource1 As ObservableCollection(Of Customer)
            Public Property ItemsSource2 As ObservableCollection(Of String)

            Public Sub New()
                ItemsSource1 = New ObservableCollection(Of Customer) From {
    New Customer With {
    .FirstName = "John",
    .LastName = "Smith",
    .Age = 24
},
    New Customer With {
    .FirstName = "George",
    .LastName = "Lucas",
    .Age = 35
},
    New Customer With {
    .FirstName = "Justin",
    .LastName = "Marks",
    .Age = 16
},
    New Customer With {
    .FirstName = "Emily",
    .LastName = "Rose",
    .Age = 40
},
    New Customer With {
    .FirstName = "Mike",
    .LastName = "Jones",
    .Age = 20
}
}

                ItemsSource2 = New ObservableCollection(Of String)()
            End Sub
        End Class
        ' << dragdropmanager-dragdroppayloadmanager-block_1-vb
    End Class


End Namespace
