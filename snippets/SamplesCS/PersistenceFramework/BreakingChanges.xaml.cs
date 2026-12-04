using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Storage;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class BreakingChanges : Window
    {
        public BreakingChanges()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-breaking-changes-block_1-cs
            // add Telerik types
            PersistenceManager manager = new PersistenceManager()
                .AllowNavigationControls()
                .AllowRichTextBoxControls();

            // add custom types
            manager.AllowedTypes.Add(typeof(MyCustomType));

            IsolatedStorageProvider isoProvider = new IsolatedStorageProvider(manager);
            // << radpersistenceframework-breaking-changes-block_1-cs
        }

        class MyCustomType
        {

        }

    }
}