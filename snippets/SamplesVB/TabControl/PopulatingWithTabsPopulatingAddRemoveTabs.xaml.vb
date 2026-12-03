Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class PopulatingWithTabsPopulatingAddRemoveTabs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_2-vb
        Private Sub AddTab()
            Dim itemToAdd As RadTabItem = New RadTabItem() With {
    .Header = "New Tab"
}
            Me.radTabControl.Items.Add(itemToAdd)
        End Sub
        ' << radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_2-vb

        ' >> radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_4-vb
        Private Sub RemoveTab(tabItemToRemove As RadTabItem)
            Me.radTabControl.Items.Remove(tabItemToRemove)
        End Sub
        ' << radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_4-vb

    End Class
End Namespace
