Imports System.Windows
Imports Telerik.Barcode

Namespace WpfApplication.SamplesCS.Barcode
    Public Partial Class SupportedTypes2dBarcodesSwissQRCodeOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_2_creating_the_swissqrcodevaluestringbuilder-vb
        Private qrCodeValue As SwissQRCodeValueStringBuilder = New SwissQRCodeValueStringBuilder(New Iban("CH4431999123000889012", IbanType.QRIBAN), SwissQRCodeCurrency.EUR, New Contact("Max Muster &amp; Söhne", New StructuredAddress("CH", "8000", "Seldwyla", "Musterstrasse", "123")), New Reference(ReferenceType.QRR, "210000000003139471430009017"), New AdditionalInformation("Order from 15.03.2021", "//S1/10/1234/11/201021/30/102673386/32/7.7/40/0:30"), New Contact("Simon Muster", New StructuredAddress("CH", "8000", "Seldwyla", "Musterstrasse", "1")), CDec(1949.75), New AlternativeProcedure("Name AV1: UV;UltraPay005;12345", "Name AV2: XY;XYService;54321"))
        ' << radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_2_creating_the_swissqrcodevaluestringbuilder-vb
        ' 
#If False Then
        ' >> radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_3_validate_and_build_barcode_value-vb
        Dim errors As String = qrCodeValue.Validate()

        If String.IsNullOrEmpty(errors) Then
            Me.Barcode.Value = qrCodeValue.BuildValue()
        End If
        ' << radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_3_validate_and_build_barcode_value-vb
#End If
        ' 
    End Class
End Namespace
