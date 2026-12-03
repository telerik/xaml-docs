Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.OfficeNavigationBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3Method()
            ' >> radofficenavigationbar-getting-started-block_3-vb
            Dim radOfficeNavigationBar As RadOfficeNavigationBar = New RadOfficeNavigationBar()

            radOfficeNavigationBar.Items.Add(New RadOfficeNavigationBarItem() With {
                .Content = "Item 1"
            })
            radOfficeNavigationBar.Items.Add(New RadOfficeNavigationBarItem() With {
                .Content = "Item 2"
            })
            radOfficeNavigationBar.Items.Add(New RadOfficeNavigationBarItem() With {
                .Content = "Item 3"
            })
            ' << radofficenavigationbar-getting-started-block_3-vb
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.OfficeNavigationBar.GettingStartedModels
    ' >> radofficenavigationbar-getting-started-block_4-vb
    Public Class ItemModel
        Public Property Name As String
    End Class
    ' << radofficenavigationbar-getting-started-block_4-vb

    ' >> radofficenavigationbar-getting-started-block_5-vb
    Public Class ItemsViewModel
        Public Sub New()
            ItemModels = New ObservableCollection(Of ItemModel) From {
    New ItemModel() With {
        .Name = "Mail"
    },
    New ItemModel() With {
        .Name = "Calendar"
    },
    New ItemModel() With {
        .Name = "People"
    }
}
        End Sub

        Public Property ItemModels As ObservableCollection(Of ItemModel)
    End Class
    ' << radofficenavigationbar-getting-started-block_5-vb
End Namespace
