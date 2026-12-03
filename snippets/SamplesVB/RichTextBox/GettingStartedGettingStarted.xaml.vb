Imports System.Windows
Imports System.ComponentModel
Imports Telerik.Windows.Documents.Model
Imports System

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radrichtextbox-getting-started-getting-started-block_6-vb
            Dim document As RadDocument
            Dim provider As Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider = New Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider()

            Using stream = Application.GetResourceStream(GetResourceUri("sampleDocument.docx")).Stream
                document = provider.Import(stream)
            End Using
            Me.radRichTextBox.Document = document
            ' << radrichtextbox-getting-started-getting-started-block_6-vb

            ' >> radrichtextbox-getting-started-getting-started-block_8-vb
            Dim documentEditor As RadDocumentEditor = New RadDocumentEditor(document)
            ' << radrichtextbox-getting-started-getting-started-block_8-vb
        End Sub

        Public Function GetResourceUri(docPath As String) As Uri
            Throw New NotImplementedException()
        End Function
    End Class

    ' >> radrichtextbox-getting-started-getting-started-block_3-vb
    Public Class ExampleDataContext
        Implements INotifyPropertyChanged
        Private xamlDataField As String

        Public Property XamlData As String
            Get
                Return xamlDataField
            End Get
            Set(value As String)
                If Not Equals(value, xamlDataField) Then
                    xamlDataField = value
                    OnPropertyChanged("XamlData")
                End If
            End Set
        End Property

        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Private Sub OnPropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class
    ' << radrichtextbox-getting-started-getting-started-block_3-vb
End Namespace
