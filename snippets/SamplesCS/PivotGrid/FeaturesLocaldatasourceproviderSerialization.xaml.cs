using Telerik.Windows.Controls;
using System.Windows;
using System.Runtime.Serialization;
using Telerik.Pivot.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderSerialization : Window
    {
        public FeaturesLocaldatasourceproviderSerialization()
        {
            this.InitializeComponent();
        }

        // >> radpivotgrid-features-localdatasourceprovider-serialization-block_1-cs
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
        // << radpivotgrid-features-localdatasourceprovider-serialization-block_1-cs

        // >> radpivotgrid-features-localdatasourceprovider-serialization-block_2-cs
        public abstract class DataProviderSerializer
        {
            public abstract IEnumerable<Type> KnownTypes { get; }

            public string Serialize(object context)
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

            public void Deserialize(object context, string savedValue)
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


        public class LocalDataSourceSerializer : DataProviderSerializer
        {
            public override IEnumerable<Type> KnownTypes
            {
                get
                {
                    return PivotSerializationHelper.KnownTypes;
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-serialization-block_2-cs
        RadPivotGrid pivotGrid = new RadPivotGrid();
        void TestMethod()
        {
            // >> radpivotgrid-features-localdatasourceprovider-serialization-block_3-cs
            string lastSerializadProvider;

            //serializiation
            LocalDataSourceSerializer providerSerialization = new LocalDataSourceSerializer();
            lastSerializadProvider = providerSerialization.Serialize(this.pivotGrid.DataProvider);

            //deserialization
            LocalDataSourceSerializer providerDeserialization = new LocalDataSourceSerializer();
            providerDeserialization.Deserialize(this.pivotGrid.DataProvider, lastSerializadProvider);
            // << radpivotgrid-features-localdatasourceprovider-serialization-block_3-cs
        }
        // >> radpivotgrid-features-localdatasourceprovider-serialization-block_4-cs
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
        // << radpivotgrid-features-localdatasourceprovider-serialization-block_4-cs
    }
    // >> radpivotgrid-features-localdatasourceprovider-serialization-block_5-cs
    public class LocalDataSourceSerializer : DataProviderSerializer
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
    // << radpivotgrid-features-localdatasourceprovider-serialization-block_5-cs
    public class DataProviderSerializer
    {
        public virtual IEnumerable<Type> KnownTypes
        {
            get
            {
                return new List<Type>();
            }
        }
    }
    internal class CustomGroupDescription
    {
    }
}