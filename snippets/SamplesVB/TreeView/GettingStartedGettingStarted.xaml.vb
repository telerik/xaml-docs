Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateTreeView()
            ' >> radtreeview-getting-started-getting-started-block_4-vb
            Dim treeView As RadTreeView = New RadTreeView()
            treeView.Items.Add(New RadTreeViewItem() With {
                .Header = "Football"
            })
            treeView.Items.Add(New RadTreeViewItem() With {
                .Header = "Tennis"
            })
            treeView.Items.Add(New RadTreeViewItem() With {
                .Header = "Cycling"
            })
            treeView.Items.Add(New RadTreeViewItem() With {
                .Header = "Basketball"
            })
            ' << radtreeview-getting-started-getting-started-block_4-vb
        End Sub

    End Class
End Namespace
