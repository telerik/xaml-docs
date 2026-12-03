Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radnavigationview-features-selection-block_1-vb
            Dim selectedItem = TryCast(Me.navigationView.SelectedItem, RadNavigationViewItem)
            ' << radnavigationview-features-selection-block_1-vb

            ' >> radnavigationview-features-selection-block_2-vb
            Dim navigationModel = TryCast(Me.navigationView.SelectedItem, NavigationItemModel)
            ' << radnavigationview-features-selection-block_2-vb
        End Sub



        ' >> radnavigationview-features-selection-block_3-vb
        Public Class NavigationItemModel
            Public Property Title As String
        End Class

        Public Class MainViewModel
            Public Property Items As ObservableCollection(Of NavigationItemModel)

            Public Sub New()
                Items = New ObservableCollection(Of NavigationItemModel)()

                For i = 1 To 3
                    Items.Add(New NavigationItemModel() With {
                        .Title = "Item " & i.ToString()
                    })
                Next
            End Sub
        End Class
        ' << radnavigationview-features-selection-block_3-vb

    End Class
End Namespace
