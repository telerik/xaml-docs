using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesSaveLoadLayoutSaveLoadTheContentOfThePanes : Window
    {
        public FeaturesSaveLoadLayoutSaveLoadTheContentOfThePanes()
        {
            this.InitializeComponent();
        }

        private object GetPaneContent(string serializationTag)
        {
            return null;
        }

        // >> raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_1_setting_serializationtag-cs
        private void radDocking_PaneGroupCreated(object sender, Telerik.Windows.Controls.Docking.ElementCreatedEventArgs e)
        {
            var newGroup = e.CreatedElement as RadPaneGroup;

            if (newGroup != null && RadDocking.GetSerializationTag(newGroup) == null)
            {
                RadDocking.SetSerializationTag(newGroup, "CustomSerializationTag");
            }
        }
        // << raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_1_setting_serializationtag-cs

        // >> raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_4_get_content_of_pane-cs
        private void radDocking_ElementLoaded(object sender, Telerik.Windows.Controls.LayoutSerializationEventArgs e)
        {
            var pane = e.AffectedElement as RadPane;
            if (pane != null)
            {
                pane.Content = this.GetPaneContent(e.AffectedElementSerializationTag);
            }
        }
        // << raddocking-features-save-load-layout-save-load-the-content-of-the-panes-example_4_get_content_of_pane-cs
    }
}