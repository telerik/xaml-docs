using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Media;
using Telerik.Windows.Documents.Model.Revisions;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesTrackChanges : Window
    {
        public FeaturesTrackChanges()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureTrackChanges()
        {
            // >> radrichtextbox-features-track-changes-block_1-cs
            this.radRichTextBox.IsTrackChangesEnabled = true;
            // << radrichtextbox-features-track-changes-block_1-cs

            // >> radrichtextbox-features-track-changes-block_2-cs
            this.radRichTextBox.TrackChangesOptions.Insert.Decoration = RevisionDecoration.ColorOnly;
            this.radRichTextBox.TrackChangesOptions.Insert.ColorOptions = new RevisionColor(Colors.Green);

            this.radRichTextBox.TrackChangesOptions.Delete.Decoration = RevisionDecoration.Underline;
            this.radRichTextBox.TrackChangesOptions.Delete.ColorOptions = new RevisionColor(Colors.Orange);

            this.radRichTextBox.TrackChangesOptions.ChangedLinesDecorationColorOptions.ColorOptions = new RevisionColor(Colors.Red);
            // << radrichtextbox-features-track-changes-block_2-cs

            // >> radrichtextbox-features-track-changes-block_3-cs
            this.radRichTextBox.CurrentUser = new UserInfo("Group", "Boby", "Boby", "bobby@telerik.com");
            // << radrichtextbox-features-track-changes-block_3-cs
        }

        public interface IDummyInterface
        {
            // >> radrichtextbox-features-track-changes-block_4-cs
            public Revision GoToPreviousRevision();

            public Revision GoToNextRevision();

            public Revision GetCurrentRevision();

            public Revision GetNextRevision();

            public Revision GetPreviousRevision();

            public IEnumerable<Revision> GetAllRevisions();
            // << radrichtextbox-features-track-changes-block_4-cs
        }
    }
}