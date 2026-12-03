using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.StructuredDocumentTags;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesContentControlsWorkingWithContentControls : Window
    {
        public FeaturesContentControlsWorkingWithContentControls()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void EnumerateAndUpdateContentControls()
        {
        // >> radrichtextbox-features-content-controls-working-with-content-controls-block_1-cs

        IEnumerable<SdtRangeStart> content_controls = this.radRichTextBox.Document.GetAnnotationMarkersOfType<SdtRangeStart>();
    foreach (SdtRangeStart item in content_controls)
    {
        Console.WriteLine("Type: {0} ID:{1}", item.SdtProperties.Type, item.SdtProperties.ID);
    }
// << radrichtextbox-features-content-controls-working-with-content-controls-block_1-cs

// >> radrichtextbox-features-content-controls-working-with-content-controls-block_2-cs

    foreach (SdtRangeStart item in content_controls)
    {
        if (item.SdtProperties.Type == SdtType.ComboBox)
        {
            ComboBoxProperties properties = item.SdtProperties as ComboBoxProperties;

    ListItem newItem = new ListItem();
    newItem.DisplayText = "New Item Text";

            properties.Items.Add(newItem);
        }
    }
// << radrichtextbox-features-content-controls-working-with-content-controls-block_2-cs
        }

        private void InsertDefaultContentControl()
        {
// >> radrichtextbox-features-content-controls-working-with-content-controls-block_3-cs

    this.radRichTextBox.InsertStructuredDocumentTag();
// OR
RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
editor.InsertStructuredDocumentTag();
// << radrichtextbox-features-content-controls-working-with-content-controls-block_3-cs
        }

        private void InsertCheckBoxContentControl()
        {
// >> radrichtextbox-features-content-controls-working-with-content-controls-block_4-cs

this.radRichTextBox.InsertStructuredDocumentTag(SdtType.CheckBox);
// OR
RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
editor.InsertStructuredDocumentTag(SdtType.CheckBox);
// << radrichtextbox-features-content-controls-working-with-content-controls-block_4-cs
        }

        private void InsertLockedContentControl()
        {
// >> radrichtextbox-features-content-controls-working-with-content-controls-block_5-cs

SdtProperties sdtProperties = new SdtProperties(SdtType.RichText)
{
    Alias = "AliasName",
    Lock = Lock.SdtContentLocked,
};
this.radRichTextBox.InsertStructuredDocumentTag(sdtProperties);
// OR
RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
editor.InsertStructuredDocumentTag(sdtProperties);
// << radrichtextbox-features-content-controls-working-with-content-controls-block_5-cs
        }

    }
}