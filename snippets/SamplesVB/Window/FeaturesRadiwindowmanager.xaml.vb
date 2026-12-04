Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesRadiwindowmanager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CloseAllWindows()
            ' >> radwindow-features-radiwindowmanager-block_2-vb
            Call RadWindowManager.Current.CloseAllWindows()
            ' << radwindow-features-radiwindowmanager-block_2-vb
        End Sub

    End Class
End Namespace
