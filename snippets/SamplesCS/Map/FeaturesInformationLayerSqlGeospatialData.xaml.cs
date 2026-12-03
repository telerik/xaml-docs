using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Collections;
using System;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerSqlGeospatialData : Window
    {
        public FeaturesInformationLayerSqlGeospatialData()
        {
            this.InitializeComponent();
        }

        private void reader_PreviewReadCompleted(object sender, Telerik.Windows.Controls.Map.PreviewReadShapesCompletedEventArgs e)
        {

        }
    }
    // >> radmap-features-information-layer-sql-geospatial-data-block_3-cs
    public class DomainServiceContext : INotifyPropertyChanged
    {
        private DomainService1 domainService1Context = new DomainService1();
        private IEnumerable locationsWKTs;
        public new IEnumerable LocationsWKTs
        {
            get
            {
                if (this.locationsWKTs == null)
                {
                    var loadOp = this.domainService1Context.Load(this.domainService1Context.GetLocationsWKTsQuery());
                    loadOp.Completed += new EventHandler(loadOp_Completed);
                }
                return this.locationsWKTs;
            }
            set
            {
                this.locationsWKTs = value;
                this.OnPropertyChanged("LocationsWKTs");
            }
        }
        private void loadOp_Completed(object sender, EventArgs e)
        {
            var loadOp = sender as LoadOperation;
            if (loadOp != null)
            {
                this.LocationsWKTs = loadOp.Entities;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }
    }
    // << radmap-features-information-layer-sql-geospatial-data-block_3-cs
    class DomainService1
    {
        internal LoadOperation GetLocationsWKTsQuery()
        {
            throw new NotImplementedException();
        }

        internal LoadOperation Load(object v)
        {
            throw new NotImplementedException();
        }
    }
    class LoadOperation
    {
        public IEnumerable Entities { get; internal set; }
        public EventHandler Completed { get; internal set; }
    }
    class Database1Entities
    {

    }
}