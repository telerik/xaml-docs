Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Automation.Peers

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PerformanceTipsTricks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-performance-tips-tricks-setting_the_maxcachedpeerssize_property_after_the_data_is_loaded_and_the_radgridview_automation_peer_are_created-vb
        Private Sub RadGridView_DataLoaded(sender As Object, e As EventArgs)
            Dim peer = TryCast(Automation.Peers.UIElementAutomationPeer.FromElement(CType(sender, RadGridView)), RadGridViewAutomationPeer)
            If peer IsNot Nothing Then
                peer.MaxCachedPeersSize = 100
            End If
        End Sub
        ' << radgridview-performance-tips-tricks-setting_the_maxcachedpeerssize_property_after_the_data_is_loaded_and_the_radgridview_automation_peer_are_created-vb
    End Class
End Namespace
