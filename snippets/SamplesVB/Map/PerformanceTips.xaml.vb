Imports System.Windows
Imports Telerik.Windows.Automation.Peers

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class PerformanceTips
        Inherits Window
        ' >> radmap-performance-tips-block_1-vb

        Public Sub New()
            AutomationManager.AutomationMode = AutomationMode.Disabled
            Me.InitializeComponent()
        End Sub
        ' << radmap-performance-tips-block_1-vb
    End Class
End Namespace
