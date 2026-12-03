using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence.Storage;
using System.IO;
using Telerik.Windows.Persistence;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class PersistenceFrameworkGettingStarted : Window
    {
        PersistenceManager persistenceManager;
        public PersistenceFrameworkGettingStarted()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-persistence-framework-getting-started-block_2-cs
            IsolatedStorageProvider isoProvider = new IsolatedStorageProvider(persistenceManager);
            isoProvider.SaveToStorage();
            // << radpersistenceframework-persistence-framework-getting-started-block_2-cs
        }



        // >> radpersistenceframework-persistence-framework-getting-started-block_4-cs
        private Stream stream;
        private void Save(object sender, RoutedEventArgs e)
        {
            PersistenceManager manager = new PersistenceManager();
            stream = manager.Save(treeView);
        }
        // << radpersistenceframework-persistence-framework-getting-started-block_4-cs

        // >> radpersistenceframework-persistence-framework-getting-started-block_5-cs
        private void Load(object sender, RoutedEventArgs e)
        {
            stream.Position = 0L;
            PersistenceManager manager = new PersistenceManager();
            manager.Load(treeView, stream);
        }
        // << radpersistenceframework-persistence-framework-getting-started-block_5-cs

    }
}