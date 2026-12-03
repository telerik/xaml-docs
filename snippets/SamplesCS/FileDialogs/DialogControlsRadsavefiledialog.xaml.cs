using Telerik.Windows.Controls;
using System.IO;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class DialogControlsRadsavefiledialog : Window
    {
        public DialogControlsRadsavefiledialog()
        {
            this.InitializeComponent();
        }

        private class Example1Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radsavefiledialog-example_1_show_a_save_file_dialog-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowSaveFileDialog();
                }

                private void ShowSaveFileDialog()
                {
                    RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
                    saveFileDialog.Owner = this;
                    saveFileDialog.ShowDialog();
                    if (saveFileDialog.DialogResult == true)
                    {
                        string selectedFileName = saveFileDialog.FileName;
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radsavefiledialog-example_1_show_a_save_file_dialog-cs
        }

        private class Example2Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radsavefiledialog-example_2_open_a_file_stream-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowSaveFileDialog();
                }

                private void ShowSaveFileDialog()
                {
                    RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
                    saveFileDialog.Owner = this;
                    saveFileDialog.ShowDialog();
                    if (saveFileDialog.DialogResult == true)
                    {
                        Stream fileStream = saveFileDialog.OpenFile();
                    }
                }
            }
            // << radfiledialogs-dialog-controls-radsavefiledialog-example_2_open_a_file_stream-cs
        }

        private class Example3Scope
        {
            private static void InitializeComponent() { }
            // >> radfiledialogs-dialog-controls-radsavefiledialog-example_3_set_the_file_name-cs
            public partial class MainWindow : Window
            {
                public MainWindow()
                {
                    InitializeComponent();
                    ShowSaveFileDialog();
                }

                private void ShowSaveFileDialog()
                {
                    RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
                    saveFileDialog.Owner = this;
                    saveFileDialog.InitialDirectory = @"C:\Program Files\Internet Explorer\";
                    saveFileDialog.FileName = @"C:\Program Files\Internet Explorer\filetosave.txt";
                    saveFileDialog.ShowDialog();
                }
            }
            // << radfiledialogs-dialog-controls-radsavefiledialog-example_3_set_the_file_name-cs
        }
    }
}