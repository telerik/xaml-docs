Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class EventsWorkingMouseLeftButtonDownEvent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-events-working-mouse-left-button-down-event-block_3-vb
        Private Sub AddEventHandler()
            Me.radTreeView.AddHandler(MouseLeftButtonDownEvent, New MouseButtonEventHandler(AddressOf radTreeView_MouseLeftButtonDown), True)
        End Sub
        Private Sub radTreeView_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)
        End Sub
        ' << radtreeview-events-working-mouse-left-button-down-event-block_3-vb
    End Class
End Namespace
