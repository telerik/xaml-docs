using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class Printing : Window
    {
        public Printing()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void PrintDocument()
        {
            // >> radrichtextbox-printing-block_2-cs
            this.radRichTextBox.Print("My document", PrintMode.Native);
            // << radrichtextbox-printing-block_2-cs

            // >> radrichtextbox-printing-block_3-cs
            PrintSettings settings = new PrintSettings()
            {
                DocumentName = "My document",
                PrintMode = PrintMode.Native,
                PrintScaling = PrintScaling.None,
                UseDefaultPrinter = true,
                PageRange = new PageRange(2, 4)
            };

            this.radRichTextBox.Print(settings);
            // << radrichtextbox-printing-block_3-cs
        }

    }
}