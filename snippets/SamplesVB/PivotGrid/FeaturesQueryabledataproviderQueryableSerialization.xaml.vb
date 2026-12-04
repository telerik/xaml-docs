Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Runtime.Serialization
Imports Telerik.Pivot.Core
Imports System.Collections.Generic
Imports System
Imports System.IO
Imports System.Linq
Imports Telerik.Pivot.Queryable

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryableSerialization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-features-queryabledataprovider-queryable-serialization-block_1-vb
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
        ' << radpivotgrid-features-queryabledataprovider-queryable-serialization-block_1-vb

        ' >> radpivotgrid-features-queryabledataprovider-queryable-serialization-block_2-vb
        Public MustInherit Class DataProviderSerializer
            Public MustOverride ReadOnly Property KnownTypes As IEnumerable(Of Type)

            Public Function Serialize(context As Object) As String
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

            Public Sub Deserialize(context As Object, savedValue As String)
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
        ' << radpivotgrid-features-queryabledataprovider-queryable-serialization-block_2-vb

        ' >> radpivotgrid-features-queryabledataprovider-queryable-serialization-block_3-vb
        Public Class QueryableProviderSerializer
            Inherits DataProviderSerializer
            Public Overrides ReadOnly Property KnownTypes As IEnumerable(Of Type)
                Get
                    Return QueryablePivotSerializationHelper.KnownTypes
                End Get
            End Property
        End Class
        ' << radpivotgrid-features-queryabledataprovider-queryable-serialization-block_3-vb

        Private PivotGrid As RadPivotGrid = New RadPivotGrid()
        Private Sub Test1()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-serialization-block_4-vb

            Dim lastSerializedProvider As String

            'serialization
            Dim serializer As QueryableProviderSerializer = New QueryableProviderSerializer()
            lastSerializedProvider = serializer.Serialize(PivotGrid.DataProvider)

            'deserialization
            Dim deserializer As QueryableProviderSerializer = New QueryableProviderSerializer()
            deserializer.Deserialize(PivotGrid.DataProvider, lastSerializedProvider)
            ' << radpivotgrid-features-queryabledataprovider-queryable-serialization-block_4-vb
        End Sub
    End Class
End Namespace
