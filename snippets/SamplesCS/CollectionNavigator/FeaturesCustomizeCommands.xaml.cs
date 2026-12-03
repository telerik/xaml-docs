using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.CollectionNavigator;

namespace WpfApplication.SamplesCS.CollectionNavigator
{
    public partial class FeaturesCustomizeCommands : Window
    {
        public FeaturesCustomizeCommands()
        {
            this.InitializeComponent();
            // >> radcollectionnavigator-features-customize-commands-example_5_assigning_the_commandprovider-cs
            this.CollectionNavigator.CommandProvider = new CustomCommandProvider(this.CollectionNavigator);
            // << radcollectionnavigator-features-customize-commands-example_5_assigning_the_commandprovider-cs
        }

        // >> radcollectionnavigator-features-customize-commands-example_1_radcollectionnavigator_s_executable_commands-cs
        void MoveCurrentToFirst() { }
        void MoveCurrentToLast() { }
        void MoveCurrentToNext() { }
        void MoveCurrentToPrevious() { }
        void BeginEdit() { }
        void Delete() { }
        void AddNew() { }
        // << radcollectionnavigator-features-customize-commands-example_1_radcollectionnavigator_s_executable_commands-cs
        bool yourBoolValue = true;
        // >> radcollectionnavigator-features-customize-commands-example_2_radcollectionnavigator_can_execute_methods-cs
        bool CanMoveCurrentToFirstExecute() { return yourBoolValue; }
        bool CanMoveCurrentToLastExecute() { return yourBoolValue; }
        bool CanMoveCurrentToNextExecute() { return yourBoolValue; }
        bool CanMoveCurrentToPreviousExecute() { return yourBoolValue; }
        bool CanBeginEditExecute() { return yourBoolValue; }
        bool CanDeleteExecute() { return yourBoolValue; }
        bool CanAddNewExecute() { return yourBoolValue; }
        // << radcollectionnavigator-features-customize-commands-example_2_radcollectionnavigator_can_execute_methods-cs

        // >> radcollectionnavigator-features-customize-commands-example_3_creating_a_class_that_provides_the_custom_commands-cs
        public class CustomCommandProvider : CollectionNavigatorBaseCommandProvider
        {
            public CustomCommandProvider() : base(null)
            {
            }
            public CustomCommandProvider(RadCollectionNavigator collectionNavigator)
                : base(collectionNavigator)
            {
            }
            //. . .
        }
        // << radcollectionnavigator-features-customize-commands-example_3_creating_a_class_that_provides_the_custom_commands-cs
        class WrapperClass : MyBaseClass
        {
            RadCollectionNavigator CollectionNavigator;

            // >> radcollectionnavigator-features-customize-commands-example_4_overriding_the_default_commands-cs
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
            // << radcollectionnavigator-features-customize-commands-example_4_overriding_the_default_commands-cs
        }
        class MyBaseClass
        {
            public virtual void MoveCurrentToNext() { }
            public virtual void MoveCurrentToPrevious()
            {
            }
        }
    }
}