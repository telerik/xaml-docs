using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesCrossThreadCollectionChangedInterval : Window
    {
        private RadGridView radGridView;

        public FeaturesCrossThreadCollectionChangedInterval()
        {
            this.InitializeComponent();
            // >> radgridview-features-cross-thread-collection-changed-interval-example_2_setting_crossthreadcollectionchangedinterval_to_3_seconds_in_code-cs
            radGridView.CrossThreadCollectionChangedInterval = TimeSpan.FromSeconds(3);
            // << radgridview-features-cross-thread-collection-changed-interval-example_2_setting_crossthreadcollectionchangedinterval_to_3_seconds_in_code-cs
        }
    }
}