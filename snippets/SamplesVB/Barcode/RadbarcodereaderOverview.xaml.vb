Imports System
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.Barcode

Namespace WpfApplication.SamplesCS.Barcode
    Public Partial Class RadbarcodereaderOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radbarcode-radbarcodereader-overview-example_3_decoding_an_image_with_the_barcodedecoder-vb
            Dim decoder As BarcodeDecoder = New BarcodeDecoder()
            decoder.DecodeTypes = BarcodeType.HeightModulated1D Or BarcodeType.TwoDimensional
            ' << radbarcode-radbarcodereader-overview-example_3_decoding_an_image_with_the_barcodedecoder-vb
        End Sub

        ' >> radbarcode-radbarcodereader-overview-example_2_decoding_an_image_with_the_barcodedecoder-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim imageUri = New Uri("../../barcode.jpg", UriKind.Relative)
            Dim imageSource = New BitmapImage(imageUri)
            Dim decoder As BarcodeDecoder = New BarcodeDecoder()
            decoder.ImageSource = imageSource
            AddHandler decoder.DecodingComplete, New EventHandler(Of DecodingEventArgs)(AddressOf OnDecodingComplete)
            decoder.StartDecoding()
        End Sub

        Private Sub OnDecodingComplete(sender As Object, e As DecodingEventArgs)
            Dim decodeResult As String

            If String.IsNullOrEmpty(e.ErrorMessage) Then
                decodeResult = String.Format("Code Type: {0}" & vbLf & "Result: {1}", e.CodeType, e.Result)
            Else
                decodeResult = e.ErrorMessage
            End If
        End Sub
        ' << radbarcode-radbarcodereader-overview-example_2_decoding_an_image_with_the_barcodedecoder-vb
        ' 
        ' 
        ' 
    End Class
End Namespace
