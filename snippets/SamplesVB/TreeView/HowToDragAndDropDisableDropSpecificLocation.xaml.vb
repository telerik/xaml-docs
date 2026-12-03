Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropDisableDropSpecificLocation
        Inherits Window
        Private radTreeViewItemTennis As RadTreeViewItem
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-disable-drop-specific-location-block_3-vb
        Private Sub DisableDropOnSpecificItem()
            radTreeViewItemTennis.IsDropAllowed = False
        End Sub
        ' << radtreeview-how-to-drag-and-drop-disable-drop-specific-location-block_3-vb

    End Class
End Namespace
