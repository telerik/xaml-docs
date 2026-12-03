using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Storage;
using System;
using Telerik.Windows.Persistence.SerializationMetadata;
using Telerik.Windows.Persistence.Core;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class FeaturesPersistenceFrameworkIsolatedStorage : Window
    {
        public FeaturesPersistenceFrameworkIsolatedStorage()
        {
            this.InitializeComponent();
        }

        // >> radpersistenceframework-features-persistence-framework-isolated-storage-block_2-cs
        private void Save(object sender, RoutedEventArgs e)
        {
            var manager = new PersistenceManager()
                .AllowNavigationControls()
                .AllowRichTextBoxControls();
            manager.AllowedTypes.Add(typeof(MyCustomType));

            IsolatedStorageProvider isoProvider = new IsolatedStorageProvider(manager);
            isoProvider.SaveToStorage();
        }

        private void Load(object sender, RoutedEventArgs e)
        {
            var manager = new PersistenceManager()
                .AllowNavigationControls()
                .AllowRichTextBoxControls();
            manager.AllowedTypes.Add(typeof(MyCustomType));

            IsolatedStorageProvider isoProvider = new IsolatedStorageProvider(manager);
            isoProvider.LoadFromStorage();
        }
        // << radpersistenceframework-features-persistence-framework-isolated-storage-block_2-cs
        class MyCustomType
        {

        }
    }

}