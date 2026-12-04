using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.RadialMenu;
using Telerik.Windows.Controls.RadialMenu.Commands;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class CommandsRadialmenu : Window
    {
        private RadRadialMenuItem menuItem = new RadRadialMenuItem();
        private RadRadialMenu radialMenu = new RadRadialMenu();

        public CommandsRadialmenu()
        {
            this.InitializeComponent();
            // >> radradialmenu-commands-radialmenu-block_1-cs
            NavigateContext context = new NavigateContext(menuItem);
            this.radialMenu.CommandService.ExecuteCommand(Telerik.Windows.Controls.RadialMenu.Commands.CommandId.NavigateToView, context);
            // << radradialmenu-commands-radialmenu-block_1-cs
        }



    }

    // >> radradialmenu-commands-radialmenu-block_2-cs
    public class CustomMenuCommand : RadialMenuCommand
    {
        public CustomMenuCommand()
        {
            this.Id = CommandId.NavigateToView;
        }

        public override void Execute(object parameter)
        {
            base.Execute(parameter);
            var context = parameter as NavigateContext;
            var source = context.MenuItemSource; // parent menu item
            var target = context.MenuItemTarget; // current menu item

            // put your custom command logic here

            this.Owner.CommandService.ExecuteDefaultCommand(CommandId.NavigateToView, context);
        }

        public override bool CanExecute(object parameter)
        {
            return true;
        }
    }
    // << radradialmenu-commands-radialmenu-block_2-cs
}