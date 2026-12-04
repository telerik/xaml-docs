using Telerik.Windows.Controls;
using System.Collections.Generic;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class DialogControlsRadopenfolderdialog : Window
    {
        public DialogControlsRadopenfolderdialog()
        {
            this.InitializeComponent();
        }

        private class Example1Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfolderdialog-example_1_show_a_open_folder_dialog-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    this.Loaded += MainWindow_Loaded;
                }

                private void MainWindow_Loaded(object sender, RoutedEventArgs e)
                {
                    ShowOpenFolderDialog();
                }

                private void ShowOpenFolderDialog()
                {
                    RadOpenFolderDialog openFolderDialog = new RadOpenFolderDialog();
                    openFolderDialog.Owner = this;
                    openFolderDialog.ShowDialog();
                    if (openFolderDialog.DialogResult == true)
                    {
                        string folderName = openFolderDialog.FileName;
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfolderdialog-example_1_show_a_open_folder_dialog-cs
        }

        private class Example3Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfolderdialog-example_3_enable_multiple_selection-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    this.Loaded += MainWindow_Loaded;
                }

                private void MainWindow_Loaded(object sender, RoutedEventArgs e)
                {
                    ShowOpenFolderDialog();
                }

                private void ShowOpenFolderDialog()
                {
                    RadOpenFolderDialog openFolderDialog = new RadOpenFolderDialog();
                    openFolderDialog.Owner = this;
                    openFolderDialog.Multiselect = true;
                    openFolderDialog.ShowDialog();
                }
            }
            // << radfiledialogs-dialog-controls-radopenfolderdialog-example_3_enable_multiple_selection-cs
        }

        private class Example3bScope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfolderdialog-example_3_get_the_selected_folder_names-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    this.Loaded += MainWindow_Loaded;
                }

                private void MainWindow_Loaded(object sender, RoutedEventArgs e)
                {
                    ShowOpenFolderDialog();
                }

                private void ShowOpenFolderDialog()
                {
                    RadOpenFolderDialog openFolderDialog = new RadOpenFolderDialog();
                    openFolderDialog.Owner = this;
                    openFolderDialog.ShowDialog();
                    if (openFolderDialog.DialogResult == true)
                    {
                        string folderPath = openFolderDialog.FileName;
                        IEnumerable<string> folderPaths = openFolderDialog.FileNames;
                        IEnumerable<string> folderNames = openFolderDialog.SafeFileNames;
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfolderdialog-example_3_get_the_selected_folder_names-cs
        }

        private void Example4Method()
        {
            // >> radfiledialogs-dialog-controls-radopenfolderdialog-example_4_set_restoredirectory_property-cs
            RadOpenFolderDialog openFolderDialog = new RadOpenFolderDialog();
            openFolderDialog.RestoreDirectory = true;
            // << radfiledialogs-dialog-controls-radopenfolderdialog-example_4_set_restoredirectory_property-cs
        }
    }
}