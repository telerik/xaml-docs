using Telerik.Windows.Controls;
using Telerik.Windows.Controls.HeatMap;
using System.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class HowtoCreateCustomHeatmapSource : Window
    {
        public HowtoCreateCustomHeatmapSource()
        {
            this.InitializeComponent();
        }

        // >> radheatmap-howto-create-custom-heatmap-source-example_1_creating_custom_data_item_that_will_store_the_information_for_each_cell_in_the_heatmap_control-cs
        public class CustomHeatMapItem
        {
            // Stores the color of the cell.
            public Color Color { get; set; }
            // Stores the value of the cell.
            public double Value { get; set; }
        }
        // << radheatmap-howto-create-custom-heatmap-source-example_1_creating_custom_data_item_that_will_store_the_information_for_each_cell_in_the_heatmap_control-cs

        // >> radheatmap-howto-create-custom-heatmap-source-example_2_implementing_the_iheatmapsource_interface-cs
        public class CustomHeatMapSource : IHeatMapSource
        {
            private CustomHeatMapItem[,] array;
            public CustomHeatMapSource(CustomHeatMapItem[,] array)
            {
                this.array = array;
            }

            public IEnumerable ItemsSource
            {
                get { return this.array; }
                set { this.array = (CustomHeatMapItem[,])value; }
            }

            public int RowsCount
            {
                get { return this.array.GetLength(0); }
            }

            public int ColumnsCount
            {
                get { return this.array.GetLength(1); }
            }

            public object GetDataItem(int rowIndex, int columnIndex)
            {
                return this.array[rowIndex, columnIndex];
            }

            public double GetValue(int rowIndex, int columnIndex)
            {
                return this.array[rowIndex, columnIndex].Value;
            }

            // Note that this method was implemented only to help us get the color from the array.
            // The method is not required by the interface.
            public Color GetColor(int rowIndex, int columnIndex)
            {
                return this.array[rowIndex, columnIndex].Color;
            }

            public void Dispose()
            {
                this.array = null;
            }
        }
        // << radheatmap-howto-create-custom-heatmap-source-example_2_implementing_the_iheatmapsource_interface-cs

        // >> radheatmap-howto-create-custom-heatmap-source-example_3_implementing_the_custom_heatmapdefinition-cs
        public class CustomHeatMapDefinition : HeatMapDefinition
        {
            private CustomHeatMapSource source;
            public CustomHeatMapDefinition(CustomHeatMapSource source)
            {
                this.source = source;
            }

            protected override IHeatMapSource Source
            {
                get { return this.source; }
            }

            protected override int GetColor(int rowIndex, int columnIndex)
            {
                int color = ToColorInt(this.source.GetColor(rowIndex, columnIndex));
                return color;
            }

            protected override object GetColumnHeader(int index)
            {
                return "Column " + index;
            }

            protected override object GetRowHeader(int index)
            {
                return "Row " + index;
            }

            protected override void OnItemsSourceChanged()
            {
            }

            private static int ToColorInt(Color color)
            {
                var scaleApha = color.A / 255d;
                return (color.A << 24) | ((byte)(color.R * scaleApha) << 16) | ((byte)(color.G * scaleApha) << 8) | (byte)(color.B * scaleApha);
            }
        }
        // << radheatmap-howto-create-custom-heatmap-source-example_3_implementing_the_custom_heatmapdefinition-cs

        // >> radheatmap-howto-create-custom-heatmap-source-example_5_populating_the_source_with_4_million_items_and_setting_the_heatmap_definition-cs

        private static Random randomGenerator = new Random();
        private static List<Color> colors = new List<Color> { Colors.Red, Colors.DarkBlue, Colors.Cornsilk, Colors.DarkGoldenrod, Colors.LightBlue, };

        // You can decide where to use this method. 
        // For example, you can call it after the InitializeComponent() call of the view where the RadHeatMap control is used.
        public void SetDefinition()
        {
            CustomHeatMapItem[,] data = this.GetData(2000, 2000);
            CustomHeatMapSource source = new CustomHeatMapSource(data);
            this.heatmap.Definition = new CustomHeatMapDefinition(source);
        }

        private CustomHeatMapItem[,] GetData(int rowsCount, int columnsCount)
        {
            CustomHeatMapItem[,] data = new CustomHeatMapItem[rowsCount, columnsCount];
            for (int row = 0; row < rowsCount; row++)
            {
                for (int column = 0; column < columnsCount; column++)
                {
                    data[row, column] = new CustomHeatMapItem { Value = row + column, Color = colors[randomGenerator.Next(0, colors.Count)] };
                }
            }
            return data;
        }
        // << radheatmap-howto-create-custom-heatmap-source-example_5_populating_the_source_with_4_million_items_and_setting_the_heatmap_definition-cs
    }
}