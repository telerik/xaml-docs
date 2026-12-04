using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesFieldsAndDocumentVariablesDocumentVariables : Window
    {
        public FeaturesFieldsAndDocumentVariablesDocumentVariables()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox editor = new RadRichTextBox();

        private void WorkWithDocumentVariables()
        {
            var documentVariables =
// >> radrichtextbox-features-fields-and-document-variables-document-variables-block_1-cs
	this.editor.Document.DocumentVariables
    // << radrichtextbox-features-fields-and-document-variables-document-variables-block_1-cs
            ;

    // >> radrichtextbox-features-fields-and-document-variables-document-variables-block_2-cs
    this.editor.Document.DocumentVariables.Add("Name", "Andrew Fuller");
	this.editor.Document.DocumentVariables["Job"] = "Software Engineer";
// << radrichtextbox-features-fields-and-document-variables-document-variables-block_2-cs

// >> radrichtextbox-features-fields-and-document-variables-document-variables-block_3-cs
	this.editor.Document.DocumentVariables.Remove("Name");
// << radrichtextbox-features-fields-and-document-variables-document-variables-block_3-cs

// >> radrichtextbox-features-fields-and-document-variables-document-variables-block_4-cs
	DocumentVariableField docVariable = new DocumentVariableField() { VariableName = "Name" };
	this.editor.InsertField(docVariable);	
// << radrichtextbox-features-fields-and-document-variables-document-variables-block_4-cs
        }

    }
}