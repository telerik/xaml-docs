Imports System.Windows

Namespace WpfApplication.SamplesCS.NotifyIcon
    Public Partial Class FeaturesTooltip
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3Method()
            ' >> radnotifyicon-features-tooltip-block_3-vb

            Dim isOpen = icon.IsTooltipOpen
            ' << radnotifyicon-features-tooltip-block_3-vb
        End Sub

    End Class
End Namespace
