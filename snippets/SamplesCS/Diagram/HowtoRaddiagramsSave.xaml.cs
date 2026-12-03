using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Forms;
using System.IO;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoRaddiagramsSave : Window
    {
        public HowtoRaddiagramsSave()
        {
            this.InitializeComponent();
        }
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

        }

        public partial class MainWindow : Window
        {
            RadDiagram diagram;

            // >> raddiagram-howto-raddiagrams-save-example_2_the_save_and_load_handlers-cs
            private string fileName;
            private void SaveButton_Click(object sender, RoutedEventArgs e)
            {
                var dialog = new SaveFileDialog();
                dialog.Filter = "XML Files|*.xml|All Files|*.*";
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    using (Stream stream = dialog.OpenFile())
                    {
                        this.fileName = dialog.FileName;
                        var serializationString = this.diagram.Save();
                        var writer = new StreamWriter(stream);
                        writer.Write(serializationString);
                        writer.Flush();
                    }
                }
            }

            private void LoadButton_Click(object sender, RoutedEventArgs e)
            {
                var dialog = new OpenFileDialog();
                dialog.Filter = "XML Files|*.xml|All Files|*.*";
                dialog.ShowDialog();
                using (Stream stream = dialog.OpenFile())
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string serializedString = reader.ReadToEnd();
                        this.diagram.Load(serializedString);
                    }
                }
            }
            // << raddiagram-howto-raddiagrams-save-example_2_the_save_and_load_handlers-cs
        }





    }
}