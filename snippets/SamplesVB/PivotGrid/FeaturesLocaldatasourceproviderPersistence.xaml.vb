Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Runtime.Serialization
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.Services
Imports WpfApplication.SamplesCS.PivotGrid.FeaturesLocaldatasourceproviderPersistence

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderPersistence
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-features-localdatasourceprovider-persistence-block_1-vb
        <DataContract>
        Public Class DataProviderSettings
            <DataMember>
            Public Property Aggregates As Object()

            <DataMember>
            Public Property Filters As Object()

            <DataMember>
            Public Property Rows As Object()

            <DataMember>
            Public Property Columns As Object()

            <DataMember>
            Public Property AggregatesLevel As Integer

            <DataMember>
            Public Property AggregatesPosition As PivotAxis
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-persistence-block_1-vb

        ' >> radpivotgrid-features-localdatasourceprovider-persistence-block_2-vb
        Public MustInherit Class DataProviderValueProvider
            Implements IValueProvider
            Public MustOverride ReadOnly Property KnownTypes As IEnumerable(Of Type)

            Public Function ProvideValue(context As Object) As String Implements IValueProvider.ProvideValue
                Dim serialized = String.Empty

                Dim dataProvider As IDataProvider = TryCast(context, IDataProvider)
                If dataProvider IsNot Nothing Then
                    Dim stream As MemoryStream = New MemoryStream()

                    Dim settings As DataProviderSettings = New DataProviderSettings() With {
    .Aggregates = dataProvider.Settings.AggregateDescriptions.OfType(Of Object)().ToArray(),
    .Filters = dataProvider.Settings.FilterDescriptions.OfType(Of Object)().ToArray(),
    .Rows = dataProvider.Settings.RowGroupDescriptions.OfType(Of Object)().ToArray(),
    .Columns = dataProvider.Settings.ColumnGroupDescriptions.OfType(Of Object)().ToArray(),
    .AggregatesLevel = dataProvider.Settings.AggregatesLevel,
    .AggregatesPosition = dataProvider.Settings.AggregatesPosition
}

                    Dim serializer As DataContractSerializer = New DataContractSerializer(GetType(DataProviderSettings), KnownTypes)
                    serializer.WriteObject(stream, settings)

                    stream.Position = 0
                    Dim streamReader = New StreamReader(stream)
                    serialized += streamReader.ReadToEnd()
                End If

                Return serialized
            End Function

            Public Sub RestoreValue(context As Object, savedValue As String) Implements IValueProvider.RestoreValue
                Dim dataProvider As IDataProvider = TryCast(context, IDataProvider)
                If dataProvider IsNot Nothing Then
                    Dim stream = New MemoryStream()
                    Dim tw = New StreamWriter(stream)
                    tw.Write(savedValue)
                    tw.Flush()
                    stream.Position = 0

                    Dim serializer As DataContractSerializer = New DataContractSerializer(GetType(DataProviderSettings), KnownTypes)
                    Dim result = serializer.ReadObject(stream)

                    dataProvider.Settings.AggregateDescriptions.Clear()
                    For Each aggregateDescription In TryCast(result, DataProviderSettings).Aggregates
                        dataProvider.Settings.AggregateDescriptions.Add(aggregateDescription)
                    Next

                    dataProvider.Settings.FilterDescriptions.Clear()
                    For Each filterDescription In TryCast(result, DataProviderSettings).Filters
                        dataProvider.Settings.FilterDescriptions.Add(filterDescription)
                    Next

                    dataProvider.Settings.RowGroupDescriptions.Clear()
                    For Each rowDescription In TryCast(result, DataProviderSettings).Rows
                        dataProvider.Settings.RowGroupDescriptions.Add(rowDescription)
                    Next

                    dataProvider.Settings.ColumnGroupDescriptions.Clear()
                    For Each columnDescription In TryCast(result, DataProviderSettings).Columns
                        dataProvider.Settings.ColumnGroupDescriptions.Add(columnDescription)
                    Next

                    dataProvider.Settings.AggregatesPosition = TryCast(result, DataProviderSettings).AggregatesPosition
                    dataProvider.Settings.AggregatesLevel = TryCast(result, DataProviderSettings).AggregatesLevel
                End If
            End Sub
        End Class


        Public Class LocalDataSourceValueProvider
            Inherits DataProviderValueProvider
            Public Overrides ReadOnly Property KnownTypes As IEnumerable(Of Type)
                Get
                    Return PivotSerializationHelper.KnownTypes
                End Get
            End Property
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-persistence-block_2-vb
        Private pivotGrid As RadPivotGrid = New RadPivotGrid()
        Private Sub TestMethod()


            ' >> radpivotgrid-features-localdatasourceprovider-persistence-block_3-vb
            Dim stream As Stream = New MemoryStream()

            Call ServiceProvider.RegisterPersistenceProvider(Of IValueProvider)(GetType(LocalDataSourceProvider), New LocalDataSourceValueProvider())
            'saving
            Dim managerSave As PersistenceManager = New PersistenceManager()
            stream = managerSave.Save(pivotGrid.DataProvider)

            'loading 
            stream.Position = 0
            Dim managerLoad As PersistenceManager = New PersistenceManager()
            managerLoad.Load(pivotGrid.DataProvider, stream)
            ' << radpivotgrid-features-localdatasourceprovider-persistence-block_3-vb
        End Sub
        ' >> radpivotgrid-features-localdatasourceprovider-persistence-block_4-vb
        <DataContract>
        Public Class CustomGroupDescription
            Inherits PropertyGroupDescriptionBase
            <DataMember>
            Public Property MyCustomProperty As String

            Protected Overrides Sub CloneOverride(source As Cloneable)
                MyCustomProperty = TryCast(source, CustomGroupDescription).MyCustomProperty
            End Sub

            Protected Overrides Function CreateInstanceCore() As Cloneable
                Return New CustomGroupDescription()
            End Function
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-persistence-block_4-vb



    End Class
    ' >> radpivotgrid-features-localdatasourceprovider-persistence-block_5-vb
    Public Class LocalDataSourceValueProvider
        Inherits DataProviderValueProvider
        Private myKnownTypes As IEnumerable(Of Type) = PivotSerializationHelper.KnownTypes.Concat(New List(Of Type)() From {
            GetType(CustomGroupDescription)
        })

        Public Overrides ReadOnly Property KnownTypes As IEnumerable(Of Type)
            Get
                Return myKnownTypes
            End Get
        End Property
    End Class
    ' << radpivotgrid-features-localdatasourceprovider-persistence-block_5-vb
End Namespace
