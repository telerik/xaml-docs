Imports Telerik.Windows.Controls.Docking
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesDragdropmode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetDragDropMode()
            ' >> raddocking-features-dragdropmode-block_2-vb
            Me.radDocking.DragDropMode = DockingDragDropMode.Deferred
            ' << raddocking-features-dragdropmode-block_2-vb
        End Sub
    End Class
End Namespace
