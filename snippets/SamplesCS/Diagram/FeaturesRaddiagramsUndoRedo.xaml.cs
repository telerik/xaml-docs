using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRaddiagramsUndoRedo : Window
    {
        public FeaturesRaddiagramsUndoRedo()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-features-raddiagrams-undo-redo-block_2-cs
        private void Undo(object sender, RoutedEventArgs e)
        {
            diagram.Undo();
        }

        private void Redo(object sender, RoutedEventArgs e)
        {
            diagram.Redo();
        }
        // << raddiagram-features-raddiagrams-undo-redo-block_2-cs
    }
}