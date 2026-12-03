using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Storage;
using System;
using Telerik.Windows.Persistence.SerializationMetadata;
using Telerik.Windows.Persistence.Core;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class FeaturesPersistenceFrameworkDefiningProperties : Window
    {
        RadButton radButton;
        public FeaturesPersistenceFrameworkDefiningProperties()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-features-persistence-framework-defining-properties-block_7-xaml
            PropertyNameMetadata propertyNameMetadata = (PropertyNameMetadata)PersistenceManager.GetSerializationOptions(this.radButton)[0];
            var widthPropertyInfo = typeof(RadButton).GetProperty("Width");
            MatchResult result = propertyNameMetadata.ShouldSerialize(widthPropertyInfo, "Width");
            // << radpersistenceframework-features-persistence-framework-defining-properties-block_7-xaml
        }

    }
}