using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using Telerik.Windows.DragDrop;
using Telerik.Windows.DragDrop.Behaviors;
using DragVisual = Telerik.Windows.DragDrop.DragVisual;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class BehaviorsCustomizingdragvisual : Window
    {
        public BehaviorsCustomizingdragvisual()
        {
            this.InitializeComponent();
        }
    }

    // >> dragdropmanager-behaviors-customizingdragvisual-example_1_creating_a_custom_drag_visual_provider-cs
    public class CustomDragVisualProvider : DependencyObject, IDragVisualProvider
    {
        public static readonly DependencyProperty DraggedItemTemplateProperty =
        DependencyProperty.Register(
            "DraggedItemTemplate",
            typeof(DataTemplate),
            typeof(CustomDragVisualProvider),
            new PropertyMetadata(null));

        public DataTemplate DraggedItemTemplate
        {
            get { return (DataTemplate)GetValue(DraggedItemTemplateProperty); }
            set { SetValue(DraggedItemTemplateProperty, value); }
        }

        public FrameworkElement CreateDragVisual(DragVisualProviderState state)
        {
            var visual = new DragVisual();
            visual.Content = state.DraggedItems.OfType<object>().FirstOrDefault();
            visual.ContentTemplate = this.DraggedItemTemplate;
            return visual;
        }

        public Point GetDragVisualOffset(DragVisualProviderState state)
        {
            return state.RelativeStartPoint;
        }

        public bool UseDefaultCursors { get; set; }
    }
    // << dragdropmanager-behaviors-customizingdragvisual-example_1_creating_a_custom_drag_visual_provider-cs

}