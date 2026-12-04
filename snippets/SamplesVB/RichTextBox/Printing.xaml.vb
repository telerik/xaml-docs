Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class Printing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub PrintDocument()
            ' >> radrichtextbox-printing-block_2-vb
            radRichTextBox.Print("My document", PrintMode.Native)
            ' << radrichtextbox-printing-block_2-vb

            ' >> radrichtextbox-printing-block_3-vb
            Dim settings As PrintSettings = New PrintSettings() With {
    .DocumentName = "My document",
    .PrintMode = PrintMode.Native,
    .PrintScaling = PrintScaling.None,
    .UseDefaultPrinter = True,
    .PageRange = New PageRange(2, 4)
}

            radRichTextBox.Print(settings)
            ' << radrichtextbox-printing-block_3-vb
        End Sub

    End Class
End Namespace
