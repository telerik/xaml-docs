Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Class CategoryList
    End Class

    Public Partial Class PopulatingWithDataDatabindingOverview
        Inherits Window
        Private radTreeView As RadTreeView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetTreeViewDataContext()
            ' >> radtreeview-populating-with-data-databinding-overview-block_3-vb
            radTreeView.DataContext = New CategoryList()
            ' << radtreeview-populating-with-data-databinding-overview-block_3-vb
        End Sub

        Private Sub SetLayoutRootDataContext()
            ' >> radtreeview-populating-with-data-databinding-overview-block_8-vb
            Me.LayoutRoot.DataContext = New CategoryList()
            ' << radtreeview-populating-with-data-databinding-overview-block_8-vb
        End Sub

    End Class
End Namespace
