Imports System
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.Navigation

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesRadwindowinterophelper
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureInterop()
            ' >> radwindow-features-radwindowinterophelper-block_3-vb
            Call RadWindowInteropHelper.SetClipMaskCornerRadius(Me, New CornerRadius(0))
            RadWindowInteropHelper.SetAllowTransparency(Me, False)
            RadWindowInteropHelper.SetOpaqueWindowBackground(Me, Brushes.Red)
            RadWindowInteropHelper.SetTitle(Me, "Custom Window")
            Call RadWindowInteropHelper.SetIcon(Me, New BitmapImage(New Uri("../../icon.png", UriKind.RelativeOrAbsolute)))
            RadWindowInteropHelper.SetShowInTaskbar(Me, True)
            ' << radwindow-features-radwindowinterophelper-block_3-vb
        End Sub

    End Class
End Namespace
