Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Layout
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesFonts
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetFontFamily()
            ' >> radrichtextbox-features-fonts-block_1-vb

            Dim span As Span = New Span()
            span.FontFamily = New FontFamily("Arial")
            ' << radrichtextbox-features-fonts-block_1-vb
        End Sub

        Private Sub WorkWithRegisteredFonts()
            ' >> radrichtextbox-features-fonts-block_3-vb

            Dim fontFamily As FontFamily = New FontFamily("Arial")
            If FontManager.HasRegisteredFontFamily(fontFamily) Then
                Dim span As Span = New Span()
                span.FontFamily = fontFamily
            End If
            ' << radrichtextbox-features-fonts-block_3-vb

            ' >> radrichtextbox-features-fonts-block_5-vb

            Dim registeredFonts As RegisteredFonts = FontManager.GetRegisteredFonts()
            ' << radrichtextbox-features-fonts-block_5-vb

            ' >> radrichtextbox-features-fonts-block_7-vb

            Call FontManager.RegisterFont(New FontFamily("Helvetica"))
            ' << radrichtextbox-features-fonts-block_7-vb

            ' >> radrichtextbox-features-fonts-block_9-vb

            Call FontManager.UnregisterFont(New FontFamily("Helvetica"))
            ' << radrichtextbox-features-fonts-block_9-vb

        End Sub
    End Class
End Namespace
