Imports Telerik.Windows.Controls
Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropEnableAutoExpandDragOver
        Inherits Window
        Private radTreeView As RadTreeView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetDropExpandDelayMethod1()
            ' >> radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_2-vb
            radTreeView.DropExpandDelay = TimeSpan.FromSeconds(5)
            ' << radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_2-vb
        End Sub

        Private Sub SetDropExpandDelayMethod2()
            ' >> radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_5-vb
            radTreeView.DropExpandDelay = TimeSpan.FromMinutes(60)
            ' << radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_5-vb
        End Sub

    End Class
End Namespace
