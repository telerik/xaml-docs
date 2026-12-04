Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToEnableHorizontalVerticalScrollbar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_4-vb
        Private Sub EnableScrollBars()
            ScrollViewer.SetHorizontalScrollBarVisibility(Me.radTreeView, ScrollBarVisibility.Visible)
            ScrollViewer.SetVerticalScrollBarVisibility(Me.radTreeView, ScrollBarVisibility.Visible)
        End Sub
        ' << radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_4-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToEnableHorizontalVerticalScrollbarBlock6

    Public Class Block6Scaffold
        Private radTreeView As RadTreeView

        ' >> radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_7-vb
        Private Sub EnableScrollBars()
            ScrollViewer.SetHorizontalScrollBarVisibility(radTreeView, ScrollBarVisibility.Auto)
            ScrollViewer.SetVerticalScrollBarVisibility(radTreeView, ScrollBarVisibility.Auto)
        End Sub
        ' << radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_7-vb
    End Class
End Namespace
