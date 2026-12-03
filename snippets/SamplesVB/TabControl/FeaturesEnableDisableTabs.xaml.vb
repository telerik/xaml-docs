Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class FeaturesEnableDisableTabs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtabcontrol-features-enable-disable-tabs-block_3-vb
            Dim newTabItem As RadTabItem = New RadTabItem()
            newTabItem.Header = "Disabled Item"
            ' Add the newly created tab item to
            ' an existing tab control “tabControl”
            Me.radTabControl.Items.Add(newTabItem)
            ' Disable the newly created tab item
            newTabItem.IsEnabled = False
            ' << radtabcontrol-features-enable-disable-tabs-block_3-vb
        End Sub



    End Class
End Namespace
