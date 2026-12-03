using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class CommandsRadialmenuitem : Window
    {
        public CommandsRadialmenuitem()
        {
            this.InitializeComponent();
        }

    }

    // >> radradialmenu-commands-radialmenuitem-block_1-cs
    public class CustomItemCommand : ICommand
    {
        public bool CanExecute(object parameter)
        {
            var radialMenuItem = parameter as RadRadialMenuItem;
            if (radialMenuItem != null)
            {
                // perform custom logic here
            }
            return true;
        }

        public void Execute(object parameter)
        {
            var radialMenuItem = parameter as RadRadialMenuItem;
            if (radialMenuItem != null)
            {
                // perform custom logic here                
            }
        }

        public event EventHandler CanExecuteChanged;
    }
    // << radradialmenu-commands-radialmenuitem-block_1-cs
}