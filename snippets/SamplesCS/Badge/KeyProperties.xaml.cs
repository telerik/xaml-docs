using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Badge
{
    public partial class KeyProperties : Window
    {
        RadBadge radBadge = new RadBadge();
        public KeyProperties()
        {
            this.InitializeComponent();

            // >> radbadge-key-properties-block_2-cs
            this.radBadge.Geometry = GeometryFactory.GetGeometry(GeometryType.Hexagon);
            // << radbadge-key-properties-block_2-cs
        }


    }
}