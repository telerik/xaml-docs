using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Storage;
using System;
using Telerik.Windows.Persistence.SerializationMetadata;
using Telerik.Windows.Persistence.Core;
using System.IO;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class FeaturesPersistenceFrameworkSaveStream : Window
    {
        public FeaturesPersistenceFrameworkSaveStream()
        {
            this.InitializeComponent();
        }

        // >> radpersistenceframework-features-persistence-framework-save-stream-block_2-cs
        private Stream stream;
        private void Save(object sender, RoutedEventArgs e)
        {
            PersistenceManager manager = new PersistenceManager();
            stream = manager.Save(treeView);
        }
        // << radpersistenceframework-features-persistence-framework-save-stream-block_2-cs

        // >> radpersistenceframework-features-persistence-framework-save-stream-block_3-cs
        private void Load(object sender, RoutedEventArgs e)
        {
            PersistenceManager manager = new PersistenceManager();
            stream.Position = 0L;
            manager.Load(treeView, stream);
        }
        // << radpersistenceframework-features-persistence-framework-save-stream-block_3-cs

    }
}