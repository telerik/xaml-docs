Imports System.Windows

Namespace WpfApplication.SamplesCS.NotifyIcon
    Public Partial Class FeaturesPopup
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block5Method()
            ' >> radnotifyicon-features-popup-block_5-vb

            icon.ShowPopup()
            ' << radnotifyicon-features-popup-block_5-vb
        End Sub

        Private Sub Block6Method()
            ' >> radnotifyicon-features-popup-block_6-vb

            icon.HidePopup()
            ' << radnotifyicon-features-popup-block_6-vb
        End Sub

        Private Sub Block8Method()
            ' >> radnotifyicon-features-popup-block_8-vb
            Dim isOpen = icon.IsPopupOpen
            ' << radnotifyicon-features-popup-block_8-vb
        End Sub

    End Class
End Namespace
