using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Events;
using Telerik.Windows.Persistence.Storage;

namespace WpfApplication.SamplesCS.PersistenceFramework
{
    public partial class PersistenceFrameworkAllowedTypes : Window
    {
        public PersistenceFrameworkAllowedTypes()
        {
            this.InitializeComponent();
            // >> radpersistenceframework-persistence-framework-allowed-types-block_1-cs
            PersistenceManager manager = new PersistenceManager();
            manager.AllowedTypes.Add(typeof(SolidColorBrush));
            // << radpersistenceframework-persistence-framework-allowed-types-block_1-cs



            // >> radpersistenceframework-persistence-framework-allowed-types-block_3-cs
            PersistenceManager persistenceManager = new PersistenceManager()
                .AllowDockingControls()
                .AllowNavigationControls();
            // << radpersistenceframework-persistence-framework-allowed-types-block_3-cs




        }
        class wrapperClass
        {
            void SetData()
            {
                PersistenceManager manager = new PersistenceManager();
                // >> radpersistenceframework-persistence-framework-allowed-types-block_4-cs
                var listBox = new System.Windows.Controls.ListBox();
                manager.AllowedTypes.Add(listBox.SelectedItems[0].GetType());
                // << radpersistenceframework-persistence-framework-allowed-types-block_4-cs
            }
        }

        class Wrapper
        {
            void SetData()
            {
                // >> radpersistenceframework-persistence-framework-allowed-types-block_2-cs
                PersistenceManager manager = new PersistenceManager();
                manager.AllowedTypes.Add(typeof(SolidColorBrush));
                // << radpersistenceframework-persistence-framework-allowed-types-block_2-cs
            }
        }


        // >> radpersistenceframework-persistence-framework-allowed-types-block_5-cs
        private void Manager_TypeRestored(object sender, TypeRestoredEventArgs e)
        {
            var type = e.Type; // Review the type and decide whether to allow the PersistenceFramework to instantiate it by adding it to the AllowedTypes collection.
        }
        // << radpersistenceframework-persistence-framework-allowed-types-block_5-cs

        class MyCustomType
        {
            void TestType()
            {
                // >> radpersistenceframework-persistence-framework-allowed-types-block_6-cs
                PersistenceManager manager = new PersistenceManager()
                                            .AllowDockingControls()
                                            .AllowNavigationControls();

                manager.AllowedTypes.Add(typeof(MyCustomType));

                IsolatedStorageProvider isoProvider = new IsolatedStorageProvider(manager);
                // << radpersistenceframework-persistence-framework-allowed-types-block_6-cs
            }

        }
    }
}