using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.CollectionNavigator;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesCollectioneditor : Window
    {
        public FeaturesCollectioneditor()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-collectioneditor-block_7-cs
            this.CollectionEditor.CommandProvider = new CustomCommandProvider(this.CollectionEditor);
            // << radpropertygrid-features-collectioneditor-block_7-cs
        }
        public class CustomCommandProvider3
        {
            // >> radpropertygrid-features-collectioneditor-block_2-cs
            void MoveCurrentToNext() { }
            void MoveCurrentToPrevious() { }
            void Delete() { }
            void AddNew() { }
            // << radpropertygrid-features-collectioneditor-block_2-cs

            // >> radpropertygrid-features-collectioneditor-block_3-cs
            bool CanMoveCurrentToNextExecute() { return true; }
            bool CanMoveCurrentToPreviousExecute() { return true; }
            bool CanDeleteExecute() { return true; }
            bool CanAddNewExecute() { return true; }
            // << radpropertygrid-features-collectioneditor-block_3-cs
        }
        // >> radpropertygrid-features-collectioneditor-block_4-cs
        public class CustomCommandProvider : CollectionNavigatorBaseCommandProvider
        {
            public CustomCommandProvider() : base(null)
            {
            }
            public CustomCommandProvider(CollectionNavigatorBase collectionEditor)
                : base(collectionEditor)
            {
                this.CollectionNavigator = collectionEditor;
            }
        }
        // << radpropertygrid-features-collectioneditor-block_4-cs

        public class CustomCommandProvider2 : CollectionNavigatorBaseCommandProvider
        {
            public CustomCommandProvider2() : base(null)
            {
            }
            // >> radpropertygrid-features-collectioneditor-block_5-cs
            public override void MoveCurrentToNext()
            {
                MessageBoxResult result = MessageBox.Show("MoveCurrentToNext ?", "MoveCurrentToNext", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    this.CollectionNavigator.MoveCurrentToNext();
                }
            }
            public override void MoveCurrentToPrevious()
            {
                MessageBoxResult result = MessageBox.Show("MoveCurrentToPrevious ?", "MoveCurrentToPrevious", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    this.CollectionNavigator.MoveCurrentToPrevious();
                }
            }
            // << radpropertygrid-features-collectioneditor-block_5-cs
        }


    }
}