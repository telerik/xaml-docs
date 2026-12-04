using Telerik.Windows.Controls;
using System;
using System.Windows;
using Telerik.Barcode;

namespace WpfApplication.SamplesCS.Barcode
{
    public partial class SupportedTypes2dBarcodesSwissQRCodeOverview : Window
    {
        public SupportedTypes2dBarcodesSwissQRCodeOverview()
        {
            this.InitializeComponent();
        }

        // >> radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_2_creating_the_swissqrcodevaluestringbuilder-cs
        SwissQRCodeValueStringBuilder qrCodeValue = new SwissQRCodeValueStringBuilder(
                new Iban("CH4431999123000889012", IbanType.QRIBAN),
                SwissQRCodeCurrency.EUR,
                new Contact("Max Muster &amp; Söhne",
                new StructuredAddress("CH", "8000", "Seldwyla", "Musterstrasse", "123")),
                new Reference(ReferenceType.QRR, "210000000003139471430009017"),
                new AdditionalInformation("Order from 15.03.2021", "//S1/10/1234/11/201021/30/102673386/32/7.7/40/0:30"),
                new Contact("Simon Muster", new StructuredAddress("CH", "8000", "Seldwyla", "Musterstrasse", "1")),
                (decimal)1949.75,
                new AlternativeProcedure("Name AV1: UV;UltraPay005;12345", "Name AV2: XY;XYService;54321"));
        // << radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_2_creating_the_swissqrcodevaluestringbuilder-cs
        /*
                // >> radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_3_validate_and_build_barcode_value-cs
                    string errors = qrCodeValue.Validate();

                    if (string.IsNullOrEmpty(errors))
                    {
                        this.Barcode.Value = qrCodeValue.BuildValue();
                    }
                // << radbarcode-supported-types-2d-barcodes-swissqrcode-overview-example_3_validate_and_build_barcode_value-cs
        */
    }
}