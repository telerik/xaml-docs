using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Linq;
using Telerik.Windows.DragDrop;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class MainPage : Window
    {
        // >> dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_2-cs
        public MainPage()
        {
            InitializeComponent();
            this.DataContext = new ObservableCollection<string>(from c in Enumerable.Range(0, 10) select "Item" + c);
            DragDropManager.AddDragInitializeHandler(SampleListBox, OnDragInitialize);
        }
        // << dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_2-cs

        // >> dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_3-cs
        private void OnDragInitialize(object sender, DragInitializeEventArgs args)
        {
            args.Data = ((FrameworkElement)args.OriginalSource).DataContext;
            args.DragVisual = new ContentControl { ContentTemplate = this.LayoutRoot.Resources["ItemTemplate"] as DataTemplate, Content = args.Data };
            args.AllowedEffects = DragDropEffects.All;
            args.Handled = true;
        }
        // << dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_3-cs

    }
}