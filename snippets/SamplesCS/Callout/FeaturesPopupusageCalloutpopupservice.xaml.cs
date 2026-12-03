using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Callout
{
    public partial class FeaturesPopupusageCalloutpopupservice : Window
    {
        public FeaturesPopupusageCalloutpopupservice()
        {
            this.InitializeComponent();
            // >> radcallout-features-popupusage-calloutpopupservice-example_1_disable_animation-cs
            CalloutPopupService.IsAnimationEnabled = false;

            // << radcallout-features-popupusage-calloutpopupservice-example_1_disable_animation-cs
        }



    }
}