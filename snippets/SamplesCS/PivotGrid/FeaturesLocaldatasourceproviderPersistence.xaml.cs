using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;
using Telerik.Windows.Persistence;
using Telerik.Windows.Persistence.Services;
using static WpfApplication.SamplesCS.PivotGrid.FeaturesLocaldatasourceproviderPersistence;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderPersistence : Window
    {
        public FeaturesLocaldatasourceproviderPersistence()
        {
            this.InitializeComponent();
        }

        // >> radpivotgrid-features-localdatasourceprovider-persistence-block_1-cs
        [DataContract]
        public class DataProviderSettings
        {
            [DataMember]
            public object[] Aggregates { get; set; }

            [DataMember]
            public object[] Filters { get; set; }

            [DataMember]
            public object[] Rows { get; set; }

            [DataMember]
            public object[] Columns { get; set; }

            [DataMember]
            public int AggregatesLevel { get; set; }

            [DataMember]
            public PivotAxis AggregatesPosition { get; set; }
        }
        // << radpivotgrid-features-localdatasourceprovider-persistence-block_1-cs

        // >> radpivotgrid-features-localdatasourceprovider-persistence-block_2-cs
        public abstract class DataProviderValueProvider : IValueProvider
        {
            public abstract IEnumerable<Type> KnownTypes { get; }

            public string ProvideValue(object context)
            {
                string serialized = string.Empty;

                IDataProvider dataProvider = context as IDataProvider;
                if (dataProvider != null)
                {
                    MemoryStream stream = new MemoryStream();

                    DataProviderSettings settings = new DataProviderSettings()
                    {
                        Aggregates = dataProvider.Settings.AggregateDescriptions.OfType<object>().ToArray(),
                        Filters = dataProvider.Settings.FilterDescriptions.OfType<object>().ToArray(),
                        Rows = dataProvider.Settings.RowGroupDescriptions.OfType<object>().ToArray(),
                        Columns = dataProvider.Settings.ColumnGroupDescriptions.OfType<object>().ToArray(),
                        AggregatesLevel = dataProvider.Settings.AggregatesLevel,
                        AggregatesPosition = dataProvider.Settings.AggregatesPosition
                    };

                    DataContractSerializer serializer = new DataContractSerializer(typeof(DataProviderSettings), KnownTypes);
                    serializer.WriteObject(stream, settings);

                    stream.Position = 0;
                    var streamReader = new StreamReader(stream);
                    serialized += streamReader.ReadToEnd();
                }

                return serialized;
            }

            public void RestoreValue(object context, string savedValue)
            {
                IDataProvider dataProvider = context as IDataProvider;
                if (dataProvider != null)
                {
                    var stream = new MemoryStream();
                    var tw = new StreamWriter(stream);
                    tw.Write(savedValue);
                    tw.Flush();
                    stream.Position = 0;

                    DataContractSerializer serializer = new DataContractSerializer(typeof(DataProviderSettings), KnownTypes);
                    var result = serializer.ReadObject(stream);

                    dataProvider.Settings.AggregateDescriptions.Clear();
                    foreach (var aggregateDescription in (result as DataProviderSettings).Aggregates)
                    {
                        dataProvider.Settings.AggregateDescriptions.Add(aggregateDescription);
                    }

                    dataProvider.Settings.FilterDescriptions.Clear();
                    foreach (var filterDescription in (result as DataProviderSettings).Filters)
                    {
                        dataProvider.Settings.FilterDescriptions.Add(filterDescription);
                    }

                    dataProvider.Settings.RowGroupDescriptions.Clear();
                    foreach (var rowDescription in (result as DataProviderSettings).Rows)
                    {
                        dataProvider.Settings.RowGroupDescriptions.Add(rowDescription);
                    }

                    dataProvider.Settings.ColumnGroupDescriptions.Clear();
                    foreach (var columnDescription in (result as DataProviderSettings).Columns)
                    {
                        dataProvider.Settings.ColumnGroupDescriptions.Add(columnDescription);
                    }

                    dataProvider.Settings.AggregatesPosition = (result as DataProviderSettings).AggregatesPosition;
                    dataProvider.Settings.AggregatesLevel = (result as DataProviderSettings).AggregatesLevel;
                }
            }
        }


        public class LocalDataSourceValueProvider : DataProviderValueProvider
        {
            public override IEnumerable<Type> KnownTypes
            {
                get
                {
                    return PivotSerializationHelper.KnownTypes;
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-persistence-block_2-cs
        RadPivotGrid pivotGrid = new RadPivotGrid();
        void TestMethod()
        {


            // >> radpivotgrid-features-localdatasourceprovider-persistence-block_3-cs
            Stream stream = new MemoryStream();

            ServiceProvider.RegisterPersistenceProvider<IValueProvider>(typeof(LocalDataSourceProvider), new LocalDataSourceValueProvider());
            //saving
            PersistenceManager managerSave = new PersistenceManager();
            stream = managerSave.Save(this.pivotGrid.DataProvider);

            //loading 
            stream.Position = 0;
            PersistenceManager managerLoad = new PersistenceManager();
            managerLoad.Load(this.pivotGrid.DataProvider, stream);
            // << radpivotgrid-features-localdatasourceprovider-persistence-block_3-cs
        }
        // >> radpivotgrid-features-localdatasourceprovider-persistence-block_4-cs
        [DataContract]
        public class CustomGroupDescription : PropertyGroupDescriptionBase
        {
            [DataMember]
            public string MyCustomProperty { get; set; }

            protected override void CloneOverride(Cloneable source)
            {
                this.MyCustomProperty = (source as CustomGroupDescription).MyCustomProperty;
            }

            protected override Cloneable CreateInstanceCore()
            {
                return new CustomGroupDescription();
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-persistence-block_4-cs



    }
    // >> radpivotgrid-features-localdatasourceprovider-persistence-block_5-cs
    public class LocalDataSourceValueProvider : DataProviderValueProvider
    {
        private IEnumerable<Type> myKnownTypes = PivotSerializationHelper.KnownTypes.Concat<Type>(new List<Type>() { typeof(CustomGroupDescription) });

        public override IEnumerable<Type> KnownTypes
        {
            get
            {
                return myKnownTypes;
            }
        }
    }
    // << radpivotgrid-features-localdatasourceprovider-persistence-block_5-cs
}