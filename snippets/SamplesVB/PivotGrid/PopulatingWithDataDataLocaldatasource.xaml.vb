Imports System.Windows
Imports Telerik.Pivot.Core.Filtering
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class PopulatingWithDataDataLocaldatasource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private Sub Test1()
            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_2-vb
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
            Me.radPivotGrid1.DataProvider = localDataProvider
            Me.radPivotFieldList1.DataProvider = localDataProvider
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_2-vb
        End Sub

        Private Sub Test2()

            Dim MyCollection As ObservableCollection(Of String) = New ObservableCollection(Of String)()

            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_3-vb
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
            localDataProvider.ItemsSource = MyCollection
            Me.radPivotGrid1.DataProvider = localDataProvider
            Me.radPivotFieldList1.DataProvider = localDataProvider
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_3-vb
        End Sub
        Private Sub Test3()
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()

            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_5-vb
            Dim propertyGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Name"
            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.Step = DateTimeStep.Month

            Using localDataProvider.DeferRefresh()
                localDataProvider.RowGroupDescriptions.Add(propertyGroupDescription)
                localDataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription)
            End Using
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_5-vb
        End Sub
        Private Sub Test4()
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()

            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_7-vb
            Dim doubleGroupDescription As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription.PropertyName = "Price"
            localDataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription)
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_7-vb
        End Sub
        Private Sub Test5()
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()

            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_9-vb
            Dim propertyAggregateDescription1 As PropertyAggregateDescription = New PropertyAggregateDescription()
            propertyAggregateDescription1.PropertyName = "Price"
            propertyAggregateDescription1.StringFormat = "C"
            propertyAggregateDescription1.AggregateFunction = AggregateFunctions.Average

            Dim propertyAggregateDescription2 As PropertyAggregateDescription = New PropertyAggregateDescription()
            propertyAggregateDescription2.PropertyName = "Quantity"

            Using localDataProvider.DeferRefresh()
                localDataProvider.AggregateDescriptions.Add(propertyAggregateDescription1)
                localDataProvider.AggregateDescriptions.Add(propertyAggregateDescription2)
            End Using
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_9-vb
        End Sub
        ' >> radpivotgrid-populating-with-data-data-localdatasource-block_11-vb
        Private Sub LocalDataSourceProvider_PrepareDescriptionForField(sender As Object, e As PrepareDescriptionForFieldEventArgs)
            Dim description = TryCast(e.Description, PropertyAggregateDescription)
            If description IsNot Nothing Then
                description.IgnoreNullValues = True
            End If
        End Sub
        ' << radpivotgrid-populating-with-data-data-localdatasource-block_11-vb
        Private Sub Test6()
            Dim localDataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
            ' >> radpivotgrid-populating-with-data-data-localdatasource-block_13-vb
            Dim txtCondition As TextCondition = New TextCondition()
            txtCondition.Comparison = TextComparison.BeginsWith
            txtCondition.Pattern = "N"

            Dim filterDescription As PropertyFilterDescription = New PropertyFilterDescription()
            filterDescription.PropertyName = "Name"
            filterDescription.Condition = txtCondition
            localDataProvider.FilterDescriptions.Add(filterDescription)
            ' << radpivotgrid-populating-with-data-data-localdatasource-block_13-vb
        End Sub
    End Class
End Namespace
