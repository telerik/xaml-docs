Imports System.Windows
Imports Telerik.Windows.Controls.RichTextBoxUI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesDocumentRuler
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly documentRuler As DocumentRuler = New DocumentRuler()

        ' >> radrichtextbox-features-document-ruler-block_3-vb
        Private Sub DocumentRuler_Loaded(sender As Object, e As RoutedEventArgs)
            documentRuler.CreateVerticalRuler = False
        End Sub
        ' << radrichtextbox-features-document-ruler-block_3-vb

        Private NotInheritable Class ReadOnlyRulerSample
            Private ReadOnly documentRuler As DocumentRuler = New DocumentRuler()

            ' >> radrichtextbox-features-document-ruler-block_4-vb
            Private Sub DocumentRuler_Loaded(sender As Object, e As RoutedEventArgs)
                documentRuler.IsReadOnly = True
            End Sub
            ' << radrichtextbox-features-document-ruler-block_4-vb
        End Class

    End Class
End Namespace
