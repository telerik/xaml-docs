using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.DataForm;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class FeaturesCustomizeCommands : Window
    {
        public FeaturesCustomizeCommands()
        {
            this.InitializeComponent();
        }

        private RadDataForm DataForm;
    }

    internal interface IExecuteLogicMethods
    {
        // >> raddataform-features-customize-commands-example_1_the_iexecutelogicmethods-cs
        void MoveCurrentToFirst();
        void MoveCurrentToLast();
        void MoveCurrentToNext();
        void MoveCurrentToPrevious();
        void BeginEdit();
        void CommitEdit();
        void Delete();
        void CancelEdit();
        void AddNew();
        // << raddataform-features-customize-commands-example_1_the_iexecutelogicmethods-cs
    }

    internal interface ICanExecuteLogicMethods
    {
        // >> raddataform-features-customize-commands-example_2_the_icanexecutelogicmethods-cs
        bool CanMoveCurrentToFirstExecute();
        bool CanMoveCurrentToLastExecute();
        bool CanMoveCurrentToNextExecute();
        bool CanMoveCurrentToPreviousExecute();
        bool CanBeginEditExecute();
        bool CanCommitEditExecute();
        bool CanDeleteExecute();
        bool CanCancelEditExecute();
        bool CanAddNewExecute();
        // << raddataform-features-customize-commands-example_2_the_icanexecutelogicmethods-cs
    }

    // >> raddataform-features-customize-commands-example_3_defining_a_custom_commandprovider-cs
    public class CustomCommandProvider : DataFormCommandProvider
    {
        public CustomCommandProvider() : base(null)
        {
        }
        public CustomCommandProvider(RadDataForm dataForm)
                : base(dataForm)
        {
            this.DataForm = dataForm;
        }
        //. . .
    }
    // << raddataform-features-customize-commands-example_3_defining_a_custom_commandprovider-cs

    public class CustomCommandProviderExtended : CustomCommandProvider
    {
        // >> raddataform-features-customize-commands-example_4_customizing_movecurrenttonext_and_movecurrenttoprevious-cs
        protected override void MoveCurrentToNext()
        {
            if (this.DataForm != null)
            {
                this.DataForm.MoveCurrentToNext();
                this.DataForm.BeginEdit();
            }
        }
        protected override void MoveCurrentToPrevious()
        {
            if (this.DataForm != null)
            {
                this.DataForm.MoveCurrentToPrevious();
                this.DataForm.BeginEdit();
            }
        }
        // << raddataform-features-customize-commands-example_4_customizing_movecurrenttonext_and_movecurrenttoprevious-cs

        // >> raddataform-features-customize-commands-example_5_customizing_commitedit_and_canceledit-cs
        protected override void CommitEdit()
        {
            MessageBoxResult result = MessageBox.Show("Commit changes for the current edit item?", "CommitEdit confirmation", MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                if (this.DataForm != null && this.DataForm.ValidateItem())
                {
                    this.DataForm.CommitEdit();
                }
            }
        }
        protected override void CancelEdit()
        {
            MessageBoxResult result = MessageBox.Show("Cancel changes for the current edit item?", "CancelEdit confirmation", MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                if (this.DataForm != null)
                {
                    this.DataForm.CancelEdit();
                }
            }
        }
        // << raddataform-features-customize-commands-example_5_customizing_commitedit_and_canceledit-cs
    }

    public partial class FeaturesCustomizeCommands
    {
        private void SetCommandProviderExample6()
        {
            // >> raddataform-features-customize-commands-example_6_set_the_commandprovider_property-cs
            this.RadDataForm1.CommandProvider = new CustomCommandProvider(this.RadDataForm1);
            // << raddataform-features-customize-commands-example_6_set_the_commandprovider_property-cs
        }

        // >> raddataform-features-customize-commands-example_7_executing_a_sequence_of_commands-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var moveToNextCommand = RadDataFormCommands.MoveCurrentToNext as RoutedUICommand;
            var editCommand = RadDataFormCommands.BeginEdit as RoutedUICommand;
            moveToNextCommand.Execute(null, this.DataForm);
            editCommand.Execute(null, this.DataForm);
        }
        // << raddataform-features-customize-commands-example_7_executing_a_sequence_of_commands-cs
    }
}