using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using System.Linq;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToAddMenuItemsToTheRadpanesMenu : Window
    {
        public HowToAddMenuItemsToTheRadpanesMenu()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.RadpanesMenuExample1
{
    // >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_1_create_singleton_command_property-cs
    public class CustomRadDockingCommands
    {
        private static RoutedUICommand closeAllPanesButThisCommand;
        public static RoutedUICommand CloseAllPanesButThisCommand
        {
            get
            {
                if (closeAllPanesButThisCommand == null)
                {
                    closeAllPanesButThisCommand = new RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", typeof(RadDockingCommands));
                }
                return closeAllPanesButThisCommand;
            }
        }
    }
    // << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_1_create_singleton_command_property-cs
}

namespace WpfApplication.SamplesCS.Docking.RadpanesMenuExample3
{
    // >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_3_implement_execute_and_canexecute_methods-cs
    public class CustomRadDockingCommands
    {
        private static RoutedUICommand closeAllPanesButThisCommand;
        public static RoutedUICommand CloseAllPanesButThisCommand
        {
            get
            {
                if (closeAllPanesButThisCommand == null)
                {
                    closeAllPanesButThisCommand = new RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", typeof(RadDockingCommands));
                }
                return closeAllPanesButThisCommand;
            }
        }

        public static void OnCloseAllPanesButThis(object sender, ExecutedRoutedEventArgs e)
        {
            RadPane pane = e.Parameter as RadPane;
            if (pane != null)
            {
                RadPaneGroup paneGroup = pane.PaneGroup;
                if (paneGroup != null)
                {
                    System.Collections.Generic.IEnumerable<RadPane> panesToClose = paneGroup.EnumeratePanes().Where(x => !x.IsHidden && x.IsPinned);
                    foreach (RadPane paneToClose in panesToClose)
                    {
                        if (paneToClose != pane)
                        {
                            paneToClose.IsHidden = true;
                        }
                    }
                }
            }
        }

        public static void OnCloseAllPanesButThisCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = false;
            RadPaneGroup paneGroup = sender as RadPaneGroup;
            if (paneGroup != null)
            {
                int childrenCount = paneGroup.EnumeratePanes().Count(x => !x.IsHidden && x.IsPinned);

                if (childrenCount > 1)
                {
                    e.CanExecute = true;
                }
                else
                {
                    e.CanExecute = false;
                }
            }
        }
    }
    // << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_3_implement_execute_and_canexecute_methods-cs
}

namespace WpfApplication.SamplesCS.Docking
{
    // >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_4_register_closeallpanesbutthiscommand_custom_command-cs
    public class CustomRadDockingCommands
    {
        private static RoutedUICommand closeAllPanesButThisCommand;

        public static RoutedUICommand CloseAllPanesButThisCommand
        {
            get
            {
                if (closeAllPanesButThisCommand == null)
                {
                    closeAllPanesButThisCommand = new RoutedUICommand("Close all panes but this!", "CloseAllPanesButThisCommand", typeof(RadDockingCommands));
                }
                return closeAllPanesButThisCommand;
            }
        }
        static CustomRadDockingCommands()
        {
            CommandManager.RegisterClassCommandBinding(typeof(RadPaneGroup), new CommandBinding(CustomRadDockingCommands.CloseAllPanesButThisCommand, OnCloseAllPanesButThis, OnCloseAllPanesButThisCanExecute));
        }

        public static void OnCloseAllPanesButThis(object sender, ExecutedRoutedEventArgs e)
        {
            RadPane pane = e.Parameter as RadPane;
            if (pane != null)
            {
                RadPaneGroup paneGroup = pane.PaneGroup;
                if (paneGroup != null)
                {
                    System.Collections.Generic.IEnumerable<RadPane> panesToClose = paneGroup.EnumeratePanes().Where(x => !x.IsHidden && x.IsPinned);
                    foreach (RadPane paneToClose in panesToClose)
                    {
                        if (paneToClose != pane)
                        {
                            paneToClose.IsHidden = true;
                        }
                    }
                }
            }
        }

        public static void OnCloseAllPanesButThisCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = false;
            RadPaneGroup paneGroup = sender as RadPaneGroup;
            if (paneGroup != null)
            {
                int childrenCount = paneGroup.EnumeratePanes().Count(x => !x.IsHidden && x.IsPinned);

                if (childrenCount > 1)
                {
                    e.CanExecute = true;
                }
                else
                {
                    e.CanExecute = false;
                }
            }
        }
    }
    // << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_4_register_closeallpanesbutthiscommand_custom_command-cs
}

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToAddMenuItemsToTheRadpanesMenu
    {
        private void SetContextMenuTemplateToNull()
        {
            // >> raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_6_set_contextmenutemplate_property_to_null_in_code_behind-cs
            radPane.ContextMenuTemplate = null;
            // << raddocking-how-to-add-menu-items-to-the-radpanes-menu-example_6_set_contextmenutemplate_property_to_null_in_code_behind-cs
        }
    }
}