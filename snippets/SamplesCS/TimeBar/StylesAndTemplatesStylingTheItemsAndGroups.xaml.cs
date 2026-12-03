using System;
using System.Collections.Generic;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class StylesAndTemplatesStylingTheItemsAndGroups : Window
    {

        public StylesAndTemplatesStylingTheItemsAndGroups()
        {
            this.InitializeComponent();
            // >> radtimebar-styles-and-templates-styling-the-items-and-groups-block_2-cs
            Random r = new Random();
            List<int> data = new List<int>();
            for (DateTime currentDate = DateTime.Today; currentDate < DateTime.Today.AddDays(100);
              currentDate = currentDate.AddDays(1))
            {
                data.Add(r.Next(0, 60));
            }
            sparkline.ItemsSource = data;
            // << radtimebar-styles-and-templates-styling-the-items-and-groups-block_2-cs
        }



    }
}