Imports Telerik.Windows.Controls
Imports System.Windows
Imports Microsoft.Win32
Imports Telerik.Windows.Documents.Model.Styles
Imports Telerik.Windows.Documents.FormatProviders.Xaml

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesStylesStyleSheets
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly editor As RadRichTextBox = New RadRichTextBox()

        Private Sub LoadStylesheet()
            ' >> radrichtextbox-features-styles-style-sheets-block_2-vb
            Dim ofd As OpenFileDialog = New OpenFileDialog()
            ofd.Filter = "Xaml Files|*.xaml"
            If ofd.ShowDialog() = True Then
                Using stream = ofd.OpenFile()
                    Dim stylesheet = XamlFormatProvider.LoadStylesheet(stream)
                    stylesheet.ApplyStylesheetToDocument(editor.Document)
                End Using
            End If
            ' << radrichtextbox-features-styles-style-sheets-block_2-vb
        End Sub

        Private Sub LoadStylesheetFromFile()
            ' >> radrichtextbox-features-styles-style-sheets-block_4-vb
            Dim ofd As OpenFileDialog = New OpenFileDialog()
            ofd.Filter = "Xaml Files|*.xaml"
            If ofd.ShowDialog() = True Then
                Using stream = ofd.OpenFile()
                    Dim stylesheet = XamlFormatProvider.LoadStylesheet(stream)
                    stylesheet.ApplyStylesheetToDocument(editor.Document)
                End Using
            End If
            ' << radrichtextbox-features-styles-style-sheets-block_4-vb
        End Sub

        Private Sub SaveStylesheet()
            ' >> radrichtextbox-features-styles-style-sheets-block_6-vb
            Dim sfd As SaveFileDialog = New SaveFileDialog()
            sfd.Filter = "Xaml Files|\*.xaml"

            If sfd.ShowDialog() = True Then
                Using stream = sfd.OpenFile()
                    Dim stylesheet As Stylesheet = New Stylesheet()
                    stylesheet.ExtractStylesheetFromDocument(editor.Document)
                    XamlFormatProvider.SaveStylesheet(stylesheet, stream)
                End Using
            End If
            ' << radrichtextbox-features-styles-style-sheets-block_6-vb
        End Sub

    End Class
End Namespace
