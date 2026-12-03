using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRaddiagramsShortcuts : Window
    {
        public FeaturesRaddiagramsShortcuts()
        {
            this.InitializeComponent();
        }

        private void AddShortcut()
        {
            // >> raddiagram-features-raddiagrams-shortcuts-block_2-cs
            diagram.InputBindings.Add(new KeyBinding(DiagramCommands.Layout, Key.L, ModifierKeys.Control));
            // << raddiagram-features-raddiagrams-shortcuts-block_2-cs
        }
    }
}