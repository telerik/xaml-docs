using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesScrolling : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public FeaturesScrolling()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> radvirtualgrid-features-scrolling-block_1-cs
            this.VirtualGrid.ScrollIndexIntoViewAsync(40, 20,
                   new Action(() =>
                   {
                       MessageBox.Show("Finished!");
                   }),
                   new Action(() =>
                   {
                       MessageBox.Show("Failed!");
                   }));
            // << radvirtualgrid-features-scrolling-block_1-cs
        }

        private void Block2()
        {
            // >> radvirtualgrid-features-scrolling-block_2-cs
            this.VirtualGrid.ScrollRowIndexIntoViewAsync(40,
                        new Action(() =>
                        {
                            MessageBox.Show("Finished!");
                        }),
                    new Action(() =>
                    {
                        MessageBox.Show("Failed!");
                    }));
            // << radvirtualgrid-features-scrolling-block_2-cs
        }

        private void Block3()
        {
            // >> radvirtualgrid-features-scrolling-block_3-cs
            this.VirtualGrid.ScrollColumnIndexIntoViewAsync(40,
                        new Action(() =>
                        {
                            MessageBox.Show("Finished!");
                        }),
                    new Action(() =>
                    {
                        MessageBox.Show("Failed!");
                    }));
            // << radvirtualgrid-features-scrolling-block_3-cs
        }

    }
}