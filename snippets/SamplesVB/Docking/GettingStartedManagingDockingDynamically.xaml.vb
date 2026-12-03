Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Docking
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class GettingStartedManagingDockingDynamically
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-getting-started-managing-docking-dynamically-block_2-vb
        Private Sub MakeFloatingDockable()
            Me.radPane1.MakeFloatingDockable()
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_2-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_3-vb
        Private Sub MakeFloatingOnly()
            Me.radPane1.MakeFloatingOnly()
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_3-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_6-vb
        Private Sub MakeDockable()
            Me.radPane1.MakeDockable()
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_6-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_8-vb
        Public Sub AddItem(item As RadPane, dockPosition As DockPosition)
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_8-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_13-vb
        Private Sub PinPane()
            Me.radPane1.IsPinned = True
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_13-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_14-vb
        Private Sub UnpinPane()
            Me.radPane1.IsPinned = False
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_14-vb

        ' >> raddocking-getting-started-managing-docking-dynamically-block_16-vb
        Private Sub ClosePane()
            Me.radPane1.IsHidden = True
        End Sub
        ' << raddocking-getting-started-managing-docking-dynamically-block_16-vb

        Private Sub ReopenPane()
            ' >> raddocking-getting-started-managing-docking-dynamically-re_opening_a_closed_pane-vb
            Me.radPane1.IsHidden = True
            ' << raddocking-getting-started-managing-docking-dynamically-re_opening_a_closed_pane-vb
        End Sub
    End Class
End Namespace
