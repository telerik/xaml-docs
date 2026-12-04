Imports System.Windows
Imports Telerik.Documents.Fixed.FormatProviders.Pdf.Filters
Imports System

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class CustomizationAndExtensibilityCustomizePdfRendering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_1-vb
        Public Class CustomFilter
            Implements IPdfFilter
            Public Function Encode(encodedObject As PdfObject, inputData As Byte()) As Byte() Implements IPdfFilter.Encode
                Throw New NotImplementedException()
            End Function

            Public Function Decode(decodedObject As PdfObject, inputData As Byte(), parms As DecodeParameters) As Byte() Implements IPdfFilter.Decode
                Throw New NotImplementedException()
            End Function

            Public ReadOnly Property Name As String Implements IPdfFilter.Name
                Get
                    Return PdfFilterNames.CCITTFaxDecode
                End Get
            End Property
        End Class
        ' << radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_1-vb

        ' >> radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_2-vb
        Private _filter As PDFAndTiffFilter

        Public Sub RegisterFilter()
            _filter = New PDFAndTiffFilter()
            FiltersManager.RegisterFilter(_filter)
        End Sub
        ' << radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_2-vb
        Friend Class PDFAndTiffFilter
            Implements IPdfFilter
            Public ReadOnly Property Name As String Implements IPdfFilter.Name
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public Function Decode(decodedObject As PdfObject, inputData As Byte(), decodeParameters As DecodeParameters) As Byte() Implements IPdfFilter.Decode
                Throw New NotImplementedException()
            End Function

            Public Function Encode(encodedObject As PdfObject, inputData As Byte()) As Byte() Implements IPdfFilter.Encode
                Throw New NotImplementedException()
            End Function

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal throw statements")>
                Shared Function __Throw(Of T)(ByVal e As Exception) As T
                    Throw e
                End Function
            End Class
        End Class
    End Class
End Namespace
