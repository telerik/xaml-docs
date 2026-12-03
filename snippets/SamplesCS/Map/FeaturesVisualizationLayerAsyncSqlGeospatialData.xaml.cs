using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerAsyncSqlGeospatialData : Window
    {
        public FeaturesVisualizationLayerAsyncSqlGeospatialData()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-async-sql-geospatial-data-block_1-cs
        public class WktItemModel
        {
            public string Name { get; set; }
            public string Geometry { get; set; }
        }

        public static class WktDataStorage
        {
            public static ObservableCollection<WktItemModel> GetData()
            {
                ObservableCollection<WktItemModel> result = new ObservableCollection<WktItemModel>();

                WktItemModel northAreaDataRow = new WktItemModel();
                northAreaDataRow.Name = "North Area";
                northAreaDataRow.Geometry = "Polygon (("
                        + "-84.3932461670301, 33.7967217961125"
                        + ", -84.418995373573 33.808989109452"
                        + ", -84.4303250244518 33.8377961143588"
                        + ", -84.4303250244518 33.8480616114576"
                        + ", -84.4320416382213 33.8563301427474"
                        + ", -84.4413113525767 33.8668784860621"
                        + ", -84.4605374267954 33.8908212383562"
                        + ", -84.447147839393 33.8996555568394"
                        + ", -84.4169354370492 33.9161818236152"
                        + ", -84.384663098182 33.9127628588944"
                        + ", -84.3788266113656 33.9133326958734"
                        + ", -84.3633770874397 33.9101985453388"
                        + ", -84.3616604736702 33.9101985453388"
                        + ", -84.3300747803108 33.9204553366171"
                        + ", -84.2957425049201 33.9198855472676"
                        + ", -84.2596936157599 33.8919612018418"
                        + ", -84.2713665893927 33.8831260863279"
                        + ", -84.2768597534552 33.8745751033359"
                        + ", -84.2905926636114 33.8640277109635"
                        + ", -84.3039822510137 33.8480616114574"
                        + ", -84.3125653198613 33.8397922798236"
                        + ", -84.3489575317754 33.8249625088656"
                        + ", -84.3589138916386 33.8226807773054"
                        + ", -84.3688702515018 33.8124122318747"
                        + ", -84.3822598389041 33.8058511269131"
                        + ", -84.3932461670301 33.7967217961125"
                        + ", -84.3932461670301 33.7967217961125"
                        + "))";
                result.Add(northAreaDataRow);

                WktItemModel store1DataRow = new WktItemModel();
                store1DataRow.Name = "Mr. Dorrell";
                store1DataRow.Geometry = "Point (-84.3827345898996 33.858244576749)";
                result.Add(store1DataRow);

                WktItemModel store2DataRow = new WktItemModel();
                store2DataRow.Name = "Family Store";
                store2DataRow.Geometry = "Point (-84.3842473557835 33.840489590028)";
                result.Add(store2DataRow);

                return result;
            }
        }
        // << radmap-features-visualization-layer-async-sql-geospatial-data-block_1-cs

        // >> radmap-features-visualization-layer-async-sql-geospatial-data-block_3-cs
        public void SetSource()
        {
            // Note that you can bind the Source property also in XAML
            this.asyncSqlGeospatialDataReader.Source = WktDataStorage.GetData();
        }
        // << radmap-features-visualization-layer-async-sql-geospatial-data-block_3-cs

    }
}