using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Fixed.FormatProviders.Pdf.Filters;
using System;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class CustomizationAndExtensibilityCustomizePdfRendering : Window
    {
        public CustomizationAndExtensibilityCustomizePdfRendering()
        {
            this.InitializeComponent();
        }

        // >> radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_1-cs
        public class CustomFilter : IPdfFilter
        {
            public byte[] Encode(PdfObject encodedObject, byte[] inputData)
            {
                throw new NotImplementedException();
            }

            public byte[] Decode(PdfObject decodedObject, byte[] inputData, DecodeParameters parms)
            {
                throw new NotImplementedException();
            }

            public string Name { get { return PdfFilterNames.CCITTFaxDecode; } }
        }
        // << radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_1-cs

        // >> radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_2-cs
        private PDFAndTiffFilter _filter;

        public void RegisterFilter()
        {
            _filter = new PDFAndTiffFilter();
            FiltersManager.RegisterFilter(_filter);
        }
        // << radpdfviewer-customization-and-extensibility-customize-pdf-rendering-block_2-cs
        class PDFAndTiffFilter : IPdfFilter
        {
            public string Name => throw new NotImplementedException();

            public byte[] Decode(PdfObject decodedObject, byte[] inputData, DecodeParameters decodeParameters)
            {
                throw new NotImplementedException();
            }

            public byte[] Encode(PdfObject encodedObject, byte[] inputData)
            {
                throw new NotImplementedException();
            }
        }
    }
}