using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ExtensionsFilemanager : Window
    {
        public ExtensionsFilemanager()
        {
            this.InitializeComponent();
        }

        public partial class MainWindow : Window
        {
            RadDiagram diagram;
            // >> raddiagram-extensions-filemanager-example_2_specify_filemanager_and_save_load_the_raddiagram-cs
            FileManager fileManager;
            public MainWindow()
            {
                fileManager = new FileManager(this.diagram);
                fileManager.CurrentFile = @"C:\Temp";
            }

            private void Load_Click(object sender, RoutedEventArgs e)
            {
                fileManager.LoadFromFile(FileLocation.Disk);
            }

            private void Save_Click(object sender, RoutedEventArgs e)
            {
                fileManager.SaveToFile(FileLocation.Disk);
            }
        }
        // << raddiagram-extensions-filemanager-example_2_specify_filemanager_and_save_load_the_raddiagram-cs
        private void Load_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}