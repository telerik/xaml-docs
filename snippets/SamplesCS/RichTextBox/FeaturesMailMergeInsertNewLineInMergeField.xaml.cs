using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMailMergeInsertNewLineInMergeField : Window
    {
        public FeaturesMailMergeInsertNewLineInMergeField()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertNewLine(RadDocumentEditor radDocumentEditor)
        {
            // >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_1-cs

            radDocumentEditor.Insert("\v");
            // << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_1-cs
        }

        private void CreateNewLineSpan()
        {
            // >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_3-cs

            Span span = new Span("\v");
            // << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_3-cs
        }

        private void CreateMergeFieldWithVerticalTab()
        {
            // >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_5-cs

            MergeField mergeField = new MergeField() { PropertyPath = "JobTitle", TextAfterIfNotEmpty = "\v" };
            // << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_5-cs
        }

        private void CreateMergeFieldWithCarriageReturn()
        {
            // >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_7-cs

            MergeField mergeField = new MergeField() { PropertyPath = "FirstName", TextAfterIfNotEmpty = "\r\n" };
            // << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_7-cs
        }

        private void InsertMergeFieldWithDocumentVariable()
        {
            // >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_9-cs

            string verticalTabSymbol = "\v";
            string verticalTabKey = "verticalTab";
            this.radRichTextBox.Document.DocumentVariables.Add(verticalTabKey, verticalTabSymbol);

            DocumentVariableField documentVariableField = new DocumentVariableField();
            documentVariableField.VariableName = verticalTabKey;

            var mergeField = new MergeField() { PropertyPath = "FirstName" };
            mergeField.SetPropertyValue(MergeField.TextAfterIfNotEmptyProperty, documentVariableField);

            this.radRichTextBox.InsertField(mergeField, FieldDisplayMode.Result);

            // << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_9-cs
        }

    }
}