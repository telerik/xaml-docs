using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Storage;
using System;
using Telerik.Windows.Persistence.Services;
using System.Reflection;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class FeaturesPersistenceFrameworkCustomPropertyProvider : Window
    {
        public FeaturesPersistenceFrameworkCustomPropertyProvider()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_1-cs
            //ServiceProvider.RegisterPersistenceProvider<ICustomPropertyProvider>(System.Type type, Telerik.Windows.Persistence.Services.IPersistenceProvider provider);
            // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_1-cs
            // >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_3-cs
            ServiceProvider.RegisterPersistenceProvider<ICustomPropertyProvider>(typeof(SampleControl), new SampleCustomPropertyProvider());
            // << radpersistenceframework-features-persistence-framework-custom-property-provider-block_3-cs
        }

        public class SampleControl : Control
        {
        }

        public class SampleCustomPropertyProvider : IPersistenceProvider
        {
        }

    }

    
}