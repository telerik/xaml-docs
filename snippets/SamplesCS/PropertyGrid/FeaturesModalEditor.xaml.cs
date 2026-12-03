using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.PropertyGrid;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesModalEditor : Window
    {
        public FeaturesModalEditor()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-modal-editor-block_1-cs
        public class CharacterInfo
        {
            public string ProtagonistName { get; set; }
        }
        // << radpropertygrid-features-modal-editor-block_1-cs
        class Wrapper44
        {
            // >> radpropertygrid-features-modal-editor-block_3-cs
            public class CharacterInfo
            {
                [Editor(typeof(TextBox), "Text", EditorStyle.Modal)]
                public string ProtagonistName { get; set; }
            }
            // << radpropertygrid-features-modal-editor-block_3-cs
        }


        // >> radpropertygrid-features-modal-editor-block_5-cs
        private void RadPropertyGrid_FieldLoaded(object sender, FieldEventArgs e)
        {
            var modalEditor = e.Field.Content as ModalEditor;

            if (modalEditor != null)
            {
                modalEditor.Foreground = Brushes.White;
                modalEditor.Background = Brushes.Orange;
            }
        }
        // << radpropertygrid-features-modal-editor-block_5-cs

        // >> radpropertygrid-features-modal-editor-block_7-cs
        private void PropertyGrid_FieldLoaded(object sender, Telerik.Windows.Controls.Data.PropertyGrid.FieldEventArgs e)
        {
            var modalEditor = e.Field.Content as ModalEditor;

            if (modalEditor != null)
            {
                modalEditor.WindowStartupLocation = WindowStartupLocation.Manual;
                modalEditor.WindowTop = 500;
                modalEditor.WindowLeft = 250;
            }
        }
        // << radpropertygrid-features-modal-editor-block_7-cs

    }
}