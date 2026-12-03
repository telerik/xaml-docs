using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropEnableAutoExpandDragOver : Window
    {
        private RadTreeView radTreeView;

        public HowToDragAndDropEnableAutoExpandDragOver()
        {
            this.InitializeComponent();
        }

        private void SetDropExpandDelayMethod1()
        {
            // >> radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_1-cs
            radTreeView.DropExpandDelay = TimeSpan.FromSeconds(5);
            // << radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_1-cs
        }

        private void SetDropExpandDelayMethod2()
        {
            // >> radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_4-cs
            radTreeView.DropExpandDelay = TimeSpan.FromMinutes(60);
            // << radtreeview-how-to-drag-and-drop-enable-auto-expand-drag-over-block_4-cs
        }

    }
}