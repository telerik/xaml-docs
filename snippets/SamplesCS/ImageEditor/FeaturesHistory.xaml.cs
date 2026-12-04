using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Media.Imaging.History;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class FeaturesHistory : Window
    {
        RadImageEditor imageEditor;
        RadImageEditorUI imageEditorUI;
        public FeaturesHistory()
        {
            this.InitializeComponent();
            // >> radimageeditor-features-history-example_1_undo_a_command-cs
            this.imageEditor.Undo();
            // << radimageeditor-features-history-example_1_undo_a_command-cs

            // >> radimageeditor-features-history-example_2_undo_a_command-cs
            this.imageEditorUI.ImageEditor.Undo();
            // << radimageeditor-features-history-example_2_undo_a_command-cs

            // >> radimageeditor-features-history-example_3_subscribe_to_currentimagechanged-cs
            this.imageEditorUI.ImageEditor.History.CurrentImageChanged += History_CurrentImageChanged;
            // << radimageeditor-features-history-example_3_subscribe_to_currentimagechanged-cs
        }
        // >> radimageeditor-features-history-example_4_handle_currentimagechanged-cs
        private bool hasImageBeenChanged;
        void History_CurrentImageChanged(object sender, EventArgs e)
        {
            ImageHistory history = (ImageHistory)sender;
            if (!history.CanRedo && !history.CanUndo)
            {
                hasImageBeenChanged = true;
            }
            else
            {
                hasImageBeenChanged = false;
            }
        }
        // << radimageeditor-features-history-example_4_handle_currentimagechanged-cs
    }
}