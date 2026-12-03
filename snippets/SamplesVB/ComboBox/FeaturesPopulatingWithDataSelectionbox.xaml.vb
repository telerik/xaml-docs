Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class FeaturesPopulatingWithDataSelectionbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcombobox-features-populating-with-data-selectionbox-example_1_setting_up_the_model-vb
        Public Class DataItem
            Public Property Name As String
        End Class
        ' << radcombobox-features-populating-with-data-selectionbox-example_1_setting_up_the_model-vb

        Private Class MainWindow
            Inherits Window
            Private Sub InitializeComponent()
            End Sub

            ' >> radcombobox-features-populating-with-data-selectionbox-example_2_setting_up_the_data-vb
            Public Sub New()
                InitializeComponent()

                Dim source = New ObservableCollection(Of DataItem)() From {
    New DataItem() With {
            .Name = "Item 1"
        },
    New DataItem() With {
            .Name = "Item 2"
        },
    New DataItem() With {
            .Name = "Item 3"
        }
}
                DataContext = source
            End Sub
            ' << radcombobox-features-populating-with-data-selectionbox-example_2_setting_up_the_data-vb
        End Class
    End Class
End Namespace
