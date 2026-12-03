using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.FieldList;
using Telerik.Pivot.Core;
using System.Linq;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesContextmenubehavior : Window
    {
        public FeaturesContextmenubehavior()
        {
            this.InitializeComponent();
        }


        public class CustomContextMenuBehavior2 : FieldListContextMenuBehavior
        {
            // >> radpivotgrid-features-contextmenubehavior-block_3-cs
            protected override RadContextMenu CreateContextMenu(object dataContext)
            {
                var contextMenu = base.CreateContextMenu(dataContext);
                if (dataContext is PropertyGroupDescription)
                {
                    RadMenuItem itemToRemove = null;
                    foreach (var item in contextMenu.Items)
                    {
                        if (item is RadMenuItem menuItem && menuItem.Header != null && menuItem.Header.Equals("Label Filter"))
                        {
                            itemToRemove = menuItem;
                            break;
                        }
                    }

                    if (itemToRemove != null)
                    {
                        contextMenu.Items.Remove(itemToRemove);
                    }

                    contextMenu.Items.Add(new RadMenuItem { Header = "Custom Menu Item", Command = new DelegateCommand(OnCustomMenuItemClickExecute) });
                }
                return contextMenu;
            }

            private void OnCustomMenuItemClickExecute(object obj)
            {
                MessageBox.Show("Clicked");
            }
            // << radpivotgrid-features-contextmenubehavior-block_3-cs
        }
        // >> radpivotgrid-features-contextmenubehavior-block_6-cs
        public void SetBehavior()
        {
            var customContextMenuBehavior = new CustomContextMenuBehavior();
            FieldListContextMenuBehavior.SetBehavior(this.radPivotFieldList, customContextMenuBehavior);
        }
        // << radpivotgrid-features-contextmenubehavior-block_6-cs

    }
    // >> radpivotgrid-features-contextmenubehavior-block_1-cs
    public class CustomContextMenuBehavior : FieldListContextMenuBehavior
    {
        protected override RadContextMenu CreateContextMenu(object dataContext)
        {
            var contextMenu = base.CreateContextMenu(dataContext);
            return contextMenu;
        }
    }
    // << radpivotgrid-features-contextmenubehavior-block_1-cs
}