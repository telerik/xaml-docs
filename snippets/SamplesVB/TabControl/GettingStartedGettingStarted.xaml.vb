Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radtabcontrol-getting-started-getting-started-block_4-vb
            Dim tabControl As RadTabControl = New RadTabControl()
            tabControl.Items.Add(New RadTabItem() With {
                .Header = "Tab 1"
            })
            tabControl.Items.Add(New RadTabItem() With {
                .Header = "Tab 2"
            })
            tabControl.Items.Add(New RadTabItem() With {
                .Header = "Tab 3"
            })
            tabControl.Items.Add(New RadTabItem() With {
                .Header = "Tab 4"
            })
            ' << radtabcontrol-getting-started-getting-started-block_4-vb
            ' >> radtabcontrol-getting-started-getting-started-block_10-vb
            Dim source = New ObservableCollection(Of TabItemModel)() From {
                    New TabItemModel() With {
        .Header = "Tab 1",
        .Content = "The content of tab 1"
    },
                    New TabItemModel() With {
        .Header = "Tab 2",
        .Content = "The content of tab 2"
    },
                    New TabItemModel() With {
        .Header = "Tab 3",
        .Content = "The content of tab 4"
    }
}
            tabControl.DataContext = source
            ' << radtabcontrol-getting-started-getting-started-block_10-vb
        End Sub


        ' >> radtabcontrol-getting-started-getting-started-block_8-vb
        Public Class TabItemModel
            Public Property Header As String
            Public Property Content As String
        End Class
        ' << radtabcontrol-getting-started-getting-started-block_8-vb



    End Class
End Namespace
