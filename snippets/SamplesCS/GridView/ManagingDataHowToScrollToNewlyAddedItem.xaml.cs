using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Specialized;
using Microsoft.Xaml.Behaviors;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToScrollToNewlyAddedItem : Window
    {
        public ManagingDataHowToScrollToNewlyAddedItem()
        {
            this.InitializeComponent();
        }

        // >> radgridview-managing-data-how-to-scroll-to-newly-added-item-example_1_the_custom_behavior-cs
        public class ScrollToNewItemBehavior : Behavior<RadGridView>
        {
            private RadGridView GridView
            {
                get
                {
                    return this.AssociatedObject as RadGridView;
                }
            }

            protected override void OnAttached()
            {
                base.OnAttached();
                this.GridView.Items.CollectionChanged += OnCollectionChanged;
            }

            protected override void OnDetaching()
            {
                base.OnDetaching();
                this.GridView.Items.CollectionChanged -= OnCollectionChanged;
            }

            private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
            {
                if (args.Action == NotifyCollectionChangedAction.Add)
                {
                    this.GridView.ScrollIntoViewAsync(args.NewItems[0], this.GridView.Columns[0], null);
                }
            }
        }
        // << radgridview-managing-data-how-to-scroll-to-newly-added-item-example_1_the_custom_behavior-cs

        // >> radgridview-managing-data-how-to-scroll-to-newly-added-item-example_2_defining_the_attached_property-cs
        public class GridViewAttachedProperties
        {
            public static bool GetScrollToNewItem(DependencyObject obj)
            {
                return (bool)obj.GetValue(ScrollToNewItemProperty);
            }

            public static void SetScrollToNewItem(DependencyObject obj, bool value)
            {
                obj.SetValue(ScrollToNewItemProperty, value);
            }

            public static readonly DependencyProperty ScrollToNewItemProperty =
                DependencyProperty.RegisterAttached("ScrollToNewItem", typeof(bool), typeof(GridViewAttachedProperties), new PropertyMetadata(false, OnScrollNewItemIntoViewChanged));

            private static void OnScrollNewItemIntoViewChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                var gridView = d as RadGridView;
                if (gridView != null)
                {
                    var scrollToNewItem = GetScrollToNewItem(d);
                    var behaviors = Interaction.GetBehaviors(d);
                    var scrollToNewItemBehavior = behaviors.SingleOrDefault(x => x is ScrollToNewItemBehavior);

                    if (scrollToNewItemBehavior != null && !scrollToNewItem)
                    {
                        behaviors.Remove(scrollToNewItemBehavior);
                    }
                    else if (scrollToNewItemBehavior == null && scrollToNewItem)
                    {
                        scrollToNewItemBehavior = new ScrollToNewItemBehavior();
                        behaviors.Add(scrollToNewItemBehavior);
                    }
                }
            }
        }
        // << radgridview-managing-data-how-to-scroll-to-newly-added-item-example_2_defining_the_attached_property-cs
    }
}