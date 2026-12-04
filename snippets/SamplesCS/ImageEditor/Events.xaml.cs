using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radimageeditor-events-imageeditorloaded_event_handler-cs
        private void RadImageEditorUI_ImageEditorLoaded(object sender, EventArgs e)
        {
            RadImageEditorUI ui = (RadImageEditorUI)sender;
            RadImageEditor imageEditor = ui.ImageEditor;
        }
        // << radimageeditor-events-imageeditorloaded_event_handler-cs
    }
}