using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Persistence;
using System.IO;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class PersistenceFrameworkDataBindingTips : Window
    {
        public PersistenceFrameworkDataBindingTips()
        {
            this.InitializeComponent();
        }

        RadButton myControl;
        Stream mySavedStream;
        // >> radpersistenceframework-persistence-framework-data-binding-tips-block_1-cs
        private void MyUserControl_Loaded(object sender, RoutedEventArgs e)
        {
            PersistenceManager manager = new PersistenceManager();
            manager.Load(myControl, mySavedStream);
        }

        // << radpersistenceframework-persistence-framework-data-binding-tips-block_1-cs

    }
}