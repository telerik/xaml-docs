using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.LayoutControl;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class FeaturesSaveLoadLayout : Window
    {
        public FeaturesSaveLoadLayout()
        {
            this.InitializeComponent();
        }

        public void SaveAndLoadLayout()
        {
            // >> radlayoutcontrol-features-save-load-layout-example_2_saving_the_layout-cs
            string serializationString = this.layoutControl.SaveToXmlString();
            // << radlayoutcontrol-features-save-load-layout-example_2_saving_the_layout-cs

            // >> radlayoutcontrol-features-save-load-layout-example_4_loading_the_layout-cs
            this.layoutControl.LoadFromXmlString(serializationString);
            // << radlayoutcontrol-features-save-load-layout-example_4_loading_the_layout-cs
        }

        // >> radlayoutcontrol-features-save-load-layout-example_3_setting_serializationid_in_code-cs
        private void layoutControl_ElementSaving(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementSavingEventArgs e)
        {
            string serializationId = RadLayoutControl.GetSerializationId(e.Element);
            if (String.IsNullOrEmpty(serializationId))
            {
                serializationId = Guid.NewGuid().ToString();
                RadLayoutControl.SetSerializationId(e.Element, serializationId);
            }
        }
        // << radlayoutcontrol-features-save-load-layout-example_3_setting_serializationid_in_code-cs

        // >> radlayoutcontrol-features-save-load-layout-example_5_create_new_instance_of_the_removed_element-cs
        private void LayoutControl_ElementLoading(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementLoadingEventArgs e)
        {
            if (e.Element == null)
            {
                e.Element = CreateElementByType(e.Info["Type"]);
            }
        }

        private FrameworkElement CreateElementByType(object type)
        {
            if (type.Equals("Telerik.Windows.Controls.LayoutControlGroup"))
            {
                return new LayoutControlGroup();
            }
            else if (type.Equals("Telerik.Windows.Controls.LayoutControlExpanderGroup"))
            {
                return new LayoutControlExpanderGroup();
            }
            else if (type.Equals("Telerik.Windows.Controls.LayoutControlTabGroup"))
            {
                return new LayoutControlTabGroup();
            }
            else if (type.Equals("Telerik.Windows.Controls.LayoutControl.LayoutControlSplitter"))
            {
                return new LayoutControlSplitter();
            }
            return null;
        }
        // << radlayoutcontrol-features-save-load-layout-example_5_create_new_instance_of_the_removed_element-cs

        public class Example6Handlers
        {
            // >> radlayoutcontrol-features-save-load-layout-example_6_saving_custom_property-cs
            private void layoutControl_ElementSaving(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementSavingEventArgs e)
            {
                // save a custom property
                e.Info["Opacity"] = e.Element.Opacity;
            }

            private void layoutControl_ElementLoading(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementLoadingEventArgs e)
            {
                // load and set the property
                var opacity = e.Info["Opacity"];
                e.Element.Opacity = double.Parse(opacity.ToString());
            }
            // << radlayoutcontrol-features-save-load-layout-example_6_saving_custom_property-cs
        }

        // >> radlayoutcontrol-features-save-load-layout-example_7_replacing_the_value_of_a_saved_property-cs
        private void layoutControl_ElementSaved(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementSerializationEventArgs e)
        {
            // replace the value of the VerticalAlignment property saved in the SerializationInfo object
            e.Info["VerticalAlignment"] = VerticalAlignment.Top;
        }
        // << radlayoutcontrol-features-save-load-layout-example_7_replacing_the_value_of_a_saved_property-cs

        // >> radlayoutcontrol-features-save-load-layout-example_8_cancel_loading-cs
        private void layoutControl_ElementLoading(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementLoadingEventArgs e)
        {
            e.Cancel = true;
        }
        // << radlayoutcontrol-features-save-load-layout-example_8_cancel_loading-cs

        public class Example9Handlers
        {
            // >> radlayoutcontrol-features-save-load-layout-example_9_cancel_saving-cs
            private void layoutControl_ElementSaving(object sender, Telerik.Windows.Controls.LayoutControl.Serialization.LayoutElementSavingEventArgs e)
            {
                e.Cancel = true;
            }
            // << radlayoutcontrol-features-save-load-layout-example_9_cancel_saving-cs
        }


    }
}