using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesSaveLoadLayoutCustomSaveLoadLayout : Window
    {
        public FeaturesSaveLoadLayoutCustomSaveLoadLayout()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-save-load-layout-custom-save-load-layout-example_2_adding_properties_to_elementproperties-cs
        private void radDocking_ElementLayoutSaving(object sender, LayoutSerializationSavingEventArgs e)
        {
            var pane = e.AffectedElement as RadPane;

            if (e.AffectedElementSerializationTag.Equals("PaneTop1") && pane != null)
            {
                e.ElementProperties.Add("CanFloat", pane.CanFloat.ToString());
            }
        }
        // << raddocking-features-save-load-layout-custom-save-load-layout-example_2_adding_properties_to_elementproperties-cs
        class WrapperClass4
        {
            // >> raddocking-features-save-load-layout-custom-save-load-layout-example_3_prevent_properties_from_saving-cs
            private void radDocking_ElementLayoutSaving(object sender, LayoutSerializationSavingEventArgs e)
            {
                var pane = e.AffectedElement as RadPane;

                if (e.AffectedElementSerializationTag.Equals("PaneTop1") && pane != null)
                {
                    e.ElementProperties.Add("CanFloat", pane.CanFloat.ToString());
                    if (e.ElementProperties.ContainsKey("Header"))
                    {
                        e.ElementProperties.Remove("Header");
                    }
                }
            }
            // << raddocking-features-save-load-layout-custom-save-load-layout-example_3_prevent_properties_from_saving-cs
        }

        class Wrapper2
        {
            // >> raddocking-features-save-load-layout-custom-save-load-layout-example_5_exclude_from_saving-cs
            private void radDocking_ElementLayoutSaving(object sender, LayoutSerializationSavingEventArgs e)
            {
                if (e.AffectedElementSerializationTag.Equals("PaneGroup") ||
                    e.AffectedElementSerializationTag.Equals("DocumentPane"))
                {
                    e.Cancel = true;
                }
            }
            // << raddocking-features-save-load-layout-custom-save-load-layout-example_5_exclude_from_saving-cs
        }



        // >> raddocking-features-save-load-layout-custom-save-load-layout-example_7_restore_value_of_saved_property-cs
        private void radDocking_ElementLoading(object sender, Telerik.Windows.Controls.LayoutSerializationLoadingEventArgs e)
        {
            var pane = e.AffectedElement as RadPane;

            if (e.AffectedElementSerializationTag.Equals("PaneTop1") && pane != null)
            {
                var canFloat = e.ElementProperties.First(p => p.Key == "CanFloat").Value.ToString();
                pane.CanFloat = (bool.Parse(canFloat));
            }
        }
        // << raddocking-features-save-load-layout-custom-save-load-layout-example_7_restore_value_of_saved_property-cs
        class WrapperClass
        {
            // >> raddocking-features-save-load-layout-custom-save-load-layout-example_8_exclude_properties_from_loading-cs
            private void radDocking_ElementLoading(object sender, Telerik.Windows.Controls.LayoutSerializationLoadingEventArgs e)
            {
                if (e.AffectedElementSerializationTag.Contains("PaneLeft"))
                {
                    if (e.ElementProperties.ContainsKey("Header"))
                    {
                        e.ElementProperties.Remove("Header");
                    }
                }
            }
            // << raddocking-features-save-load-layout-custom-save-load-layout-example_8_exclude_properties_from_loading-cs
        }



        // >> raddocking-features-save-load-layout-custom-save-load-layout-example_9_custom_loading_of_elements-cs
        private void radDocking_CustomElementLoading(object sender, LayoutSerializationCustomLoadingEventArgs e)
        {
            if (e.CustomElementTypeName == "MyRadPane")
            {
                e.SetAffectedElement(new MyRadPane());
            }
        }
        // << raddocking-features-save-load-layout-custom-save-load-layout-example_9_custom_loading_of_elements-cs
        class MyRadPane : RadPane
        {

        }
        // >> raddocking-features-save-load-layout-custom-save-load-layout-example_10_prevent_element_from_cleaning-cs
        private void radDocking_ElementLayoutCleaning(object sender, LayoutSerializationCleaningEventArgs e)
        {
            if (e.AffectedElementSerializationTag.Contains("PaneLeft"))
            {
                e.Cancel = true;
            }
        }
        // << raddocking-features-save-load-layout-custom-save-load-layout-example_10_prevent_element_from_cleaning-cs
    }
}