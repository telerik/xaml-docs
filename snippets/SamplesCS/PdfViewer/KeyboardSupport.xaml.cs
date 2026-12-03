using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class KeyboardSupport : Window
    {
        RadPdfViewer pdfViewer;
        public KeyboardSupport()
        {
            this.InitializeComponent();
            // >> radpdfviewer-keyboard-support-block_2-cs
            this.pdfViewer.ClearDocument();
            this.pdfViewer.KeyBindings.Add(new KeyBinding(this.pdfViewer.CommandDescriptors.PageUpCommandDescriptor.Command, new KeyGesture(Key.PageUp)));
            this.pdfViewer.KeyBindings.RegisterCommandDescriptor(this.pdfViewer.CommandDescriptors.PageDownCommandDescriptor, Key.PageDown);
            // << radpdfviewer-keyboard-support-block_2-cs

        }
        // >> radpdfviewer-keyboard-support-block_1-cs
        public void Clear() { }                                               //Clears the collection

        public void SetInputBindings(InputBindingCollection inputBindings) { } //Clears the current KeyBindings and sets the new ones.
        public void Add(InputBinding inputBinding) { }
        public void AddRange(IEnumerable<InputBinding> inputBindings) { }
        public void RegisterCommand(ICommand command, Key key, ModifierKeys modifierKeys = ModifierKeys.None, object commandParameter = null) { }
        // << radpdfviewer-keyboard-support-block_1-cs
    }
}