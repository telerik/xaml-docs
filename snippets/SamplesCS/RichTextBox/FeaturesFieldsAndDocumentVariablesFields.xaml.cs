using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesFieldsAndDocumentVariablesFields : Window
    {
        public FeaturesFieldsAndDocumentVariablesFields()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertAndUpdateField(FieldRangeStart fieldRangeStart)
        {
            // >> radrichtextbox-features-fields-and-document-variables-fields-block_1-cs
            this.radRichTextBox.InsertField(new PageField());
            // << radrichtextbox-features-fields-and-document-variables-fields-block_1-cs

            // >> radrichtextbox-features-fields-and-document-variables-fields-block_2-cs
            this.radRichTextBox.UpdateField(fieldRangeStart);
            // << radrichtextbox-features-fields-and-document-variables-fields-block_2-cs
        }
    }
}