using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents.Model.StructuredDocumentTags;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesContentControlsContentControls : Window
    {
        public FeaturesContentControlsContentControls()
        {
            this.InitializeComponent();
        }

        private void CreateCheckBoxProperties()
        {
        // >> radrichtextbox-features-content-controls-content-controls-block_1-cs

        SdtCheckBoxState checkedBoxState = new SdtCheckBoxState();
        checkedBoxState.Font = new FontFamily("Arial");
        checkedBoxState.CharacterCode = 0040;

    SdtCheckBoxState uncheckedBoxState = new SdtCheckBoxState();
        uncheckedBoxState.Font = new FontFamily("Arial");
        uncheckedBoxState.CharacterCode = 0024;

    CheckBoxProperties properties = new CheckBoxProperties();
        properties.CheckedState = checkedBoxState;
    properties.UncheckedState = uncheckedBoxState;
    properties.Checked = true;
// << radrichtextbox-features-content-controls-content-controls-block_1-cs
        }

        private void CreateComboBoxProperties()
        {
// >> radrichtextbox-features-content-controls-content-controls-block_2-cs

    List<ListItem> items = new List<ListItem>();
        items.Add(new ListItem() { DisplayText = "Choice 1", Value = "a" });
    items.Add(new ListItem() { DisplayText = "Choice 2", Value = "b" });

    ComboBoxProperties properties = new ComboBoxProperties();
        properties.Items = items;
    properties.SelectedItem = items.Where(li => li.Value == "a").FirstOrDefault();
        // << radrichtextbox-features-content-controls-content-controls-block_2-cs
        }

        private void CreateDateProperties()
        {
        // >> radrichtextbox-features-content-controls-content-controls-block_3-cs

        DateProperties properties = new DateProperties();
        properties.DateFormat = "MM/dd/yyyy H:mm";
    properties.Language = new CultureInfo("bg-BG");
        properties.FullDate = DateTime.Now;
    properties.Calendar = SdtCalendar.Gregorian;
    properties.DateMappingType = DateMappingType.DateTime;
// << radrichtextbox-features-content-controls-content-controls-block_3-cs
        }

        private void CreateTextProperties()
        {
// >> radrichtextbox-features-content-controls-content-controls-block_4-cs

    TextProperties properties = new TextProperties();
        properties.IsMultiline = true;
// << radrichtextbox-features-content-controls-content-controls-block_4-cs
        }

        private void CreateRepeatingSectionProperties()
        {
// >> radrichtextbox-features-content-controls-content-controls-block_5-cs

    RepeatingSectionProperties properties = new RepeatingSectionProperties();
        properties.SectionTitle = "Title";
    properties.AllowInsertAndDeleteSections = true;
// << radrichtextbox-features-content-controls-content-controls-block_5-cs
        }

    }
}