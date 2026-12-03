Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class GroupItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Namespace GroupItemsNS
        ' >> radlistbox-group-items-block_1-vb
        Public Class Item
            Public Property Group As String
            Public Property Name As String
        End Class
        ' << radlistbox-group-items-block_1-vb

        Public Class ViewModel
            ' >> radlistbox-group-items-block_2-vb
            Public Property Collection As ObservableCollection(Of Item)
            Public Property CollectionView As CollectionViewSource
            Public Sub New()
                Collection = New ObservableCollection(Of Item) From {
    New Item With {
            .Group = "GroupA",
            .Name = "Item 1"
        },
    New Item With {
            .Group = "GroupA",
            .Name = "Item 2"
        },
    New Item With {
            .Group = "GroupA",
            .Name = "Item 3"
        },
    New Item With {
            .Group = "GroupA",
            .Name = "Item 4"
        },
    New Item With {
            .Group = "GroupA",
            .Name = "Item 5"
        },
    New Item With {
            .Group = "GroupA",
            .Name = "Item 6"
        },
    New Item With {
            .Group = "GroupB",
            .Name = "Item 1"
        },
    New Item With {
            .Group = "GroupB",
            .Name = "Item 2"
        },
    New Item With {
            .Group = "GroupB",
            .Name = "Item 3"
        }
}
                Dim view = New CollectionViewSource()
                view.GroupDescriptions.Add(New PropertyGroupDescription("Group"))
                view.Source = Collection
                CollectionView = view
            End Sub
            ' << radlistbox-group-items-block_2-vb
        End Class
    End Namespace
End Namespace
