Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesTreeviewItemFeautresTreeviewitemEnableDisableItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_5-vb
        Private Sub DisableTreeViewItem()
            Me.radTreeViewItemSoccer1.IsEnabled = False
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_5-vb

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_7-vb
        Private Sub DisableTreeView()
            Me.radTreeView.IsEnabled = False
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_7-vb

        Private Sub radTreeViewItemSoccer_IsEnabledChanged(sender As Object, e As DependencyPropertyChangedEventArgs)
        End Sub

        Private Sub WireUpIsEnabledChanged()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_10-vb
            AddHandler Me.radTreeViewItemSoccer1.IsEnabledChanged, New DependencyPropertyChangedEventHandler(AddressOf radTreeViewItemSoccer_IsEnabledChanged)
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_10-vb
        End Sub

    End Class
End Namespace
