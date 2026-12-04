Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class DragAndDropCustomizeTheDragvisualprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radlistbox-drag-and-drop-customize-the-dragvisualprovider-block_1-vb
        Public Class Country
            Public Property Name As String
            Public Property Capital As String
            Public Property Id As Integer
        End Class
        ' << radlistbox-drag-and-drop-customize-the-dragvisualprovider-block_1-vb

        ' >> radlistbox-drag-and-drop-customize-the-dragvisualprovider-block_2-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Public Sub New()
                Countries = New ObservableCollection(Of Country)() From {
    New Country() With {
        .Name = "Australia",
        .Capital = "Canberra",
        .Id = 1
    },
    New Country() With {
        .Name = "Bulgaria",
        .Capital = "Sofia",
        .Id = 2
    },
    New Country() With {
        .Name = "Canada",
        .Capital = "Ottawa",
        .Id = 3
    },
    New Country() With {
        .Name = "Denmark",
        .Capital = "Copenhagen",
        .Id = 4
    },
    New Country() With {
        .Name = "France",
        .Capital = "Paris",
        .Id = 5
    },
    New Country() With {
        .Name = "Germany",
        .Capital = "Berlin",
        .Id = 6
    },
    New Country() With {
        .Name = "India",
        .Capital = "New Delhi",
        .Id = 7
    },
    New Country() With {
        .Name = "Italy",
        .Capital = "Rome",
        .Id = 8
    },
    New Country() With {
        .Name = "Norway",
        .Capital = "Oslo",
        .Id = 9
    },
    New Country() With {
        .Name = "Russia",
        .Capital = "Moscow",
        .Id = 10
    },
    New Country() With {
        .Name = "Spain ",
        .Capital = "Madrid",
        .Id = 11
    },
    New Country() With {
        .Name = "United Kingdom",
        .Capital = "London",
        .Id = 12
    },
    New Country() With {
        .Name = "United States",
        .Capital = "Washington, D.C.",
        .Id = 13
    }
}
            End Sub
            Public Property Countries As ObservableCollection(Of Country)
        End Class
        ' << radlistbox-drag-and-drop-customize-the-dragvisualprovider-block_2-vb

    End Class
End Namespace
