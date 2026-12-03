using Telerik.Windows.Controls;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class DialogControlsRadopenfiledialog : Window
    {
        public DialogControlsRadopenfiledialog()
        {
            this.InitializeComponent();
        }

        private class Example1Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_1_show_a_open_file_dialog-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowOpenFileDialog();
                }

                private void ShowOpenFileDialog()
                {
                    RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
                    openFileDialog.Owner = this;
                    openFileDialog.ShowDialog();
                    if (openFileDialog.DialogResult == true)
                    {
                        string fileName = openFileDialog.FileName;
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_1_show_a_open_file_dialog-cs
        }

        private class Example2Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_2_open_a_file_stream-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowOpenFileDialog();
                }

                private void ShowOpenFileDialog()
                {
                    RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
                    openFileDialog.Owner = this;
                    openFileDialog.ShowDialog();
                    if (openFileDialog.DialogResult == true)
                    {
                        Stream fileStream = openFileDialog.OpenFile();
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_2_open_a_file_stream-cs
        }

        // >> radfiledialogs-dialog-controls-radopenfiledialog-example_3_enable_multiple_selection-cs
        private void ShowOpenFileDialog()
        {
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = this;
            openFileDialog.Multiselect = true;
            openFileDialog.ShowDialog();
        }
        // << radfiledialogs-dialog-controls-radopenfiledialog-example_3_enable_multiple_selection-cs

        private class Example3Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_3_get_the_selected_file_names-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowOpenFileDialog();
                }

                private void ShowOpenFileDialog()
                {
                    RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
                    openFileDialog.Owner = this;
                    openFileDialog.Multiselect = true;
                    openFileDialog.ShowDialog();
                    if (openFileDialog.DialogResult == true)
                    {
                        string filePath = openFileDialog.FileName;
                        IEnumerable<string> filePaths = openFileDialog.FileNames;
                        IEnumerable<string> fileNames = openFileDialog.SafeFileNames;
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_3_get_the_selected_file_names-cs
        }

        private void Example4Method()
        {
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_4_set_restoredirectory_property-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.RestoreDirectory = true;
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_4_set_restoredirectory_property-cs
        }

        private class Example4bScope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_4_enabling_the_readonly_checkbox-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowOpenFileDialog();
                }

                private void ShowOpenFileDialog()
                {
                    RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
                    openFileDialog.Owner = this;
                    openFileDialog.ShowReadOnly = true;
                    openFileDialog.ReadOnlyChecked = true;
                    openFileDialog.ShowDialog();
                }
            }
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_4_enabling_the_readonly_checkbox-cs
        }

        private class Example5Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radopenfiledialog-example_5_using_the_dereferencelinks_property-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowOpenFileDialog();
                }

                private void ShowOpenFileDialog()
                {
                    RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
                    openFileDialog.Owner = this;
                    openFileDialog.DereferenceLinks = true;
                    openFileDialog.ShowDialog();
                    if (openFileDialog.DialogResult == true)
                    {
                        string filePath = openFileDialog.FileName;
                        // If the selected file was C:\Users\\<user>\Desktop\Shortcut.lnk, for example,
                        // the FileName property will now contain the actual location of the file,
                        // for example - C:\Program Files\Program\Shortcut.exe.
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radopenfiledialog-example_5_using_the_dereferencelinks_property-cs
        }
    }
}