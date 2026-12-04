Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Pivot.Queryable
Imports Telerik.Pivot.Queryable.Filtering
Imports System.Linq

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class PopulatingWithDataDataQueryable
        Inherits Window
        Private _MyCollection As System.Linq.IQueryable

        Public Property MyCollection As IQueryable
            Get
                Return _MyCollection
            End Get
            Private Set(value As IQueryable)
                _MyCollection = value
            End Set
        End Property

        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radPivotFieldList1 As RadPivotFieldList = New RadPivotFieldList()
        Private radPivotGrid1 As RadPivotGrid = New RadPivotGrid()
        Private Sub Test1()

            ' >> radpivotgrid-populating-with-data-data-queryable-block_2-vb
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()
            radPivotGrid1.DataProvider = queryableDataProvider
            radPivotFieldList1.DataProvider = queryableDataProvider
            ' << radpivotgrid-populating-with-data-data-queryable-block_2-vb
        End Sub
        Private Sub Test2()

            ' >> radpivotgrid-populating-with-data-data-queryable-block_3-vb
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()
            queryableDataProvider.Source = MyCollection
            radPivotGrid1.DataProvider = queryableDataProvider
            radPivotFieldList1.DataProvider = queryableDataProvider
            ' << radpivotgrid-populating-with-data-data-queryable-block_3-vb
        End Sub
        Private Sub Test3()
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()

            ' >> radpivotgrid-populating-with-data-data-queryable-block_5-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"

            Dim freightCountryGroupDescription = New QueryableDoubleGroupDescription()
            freightCountryGroupDescription.PropertyName = "Freight"

            Dim orderDateCountryGroupDescription = New QueryableDateTimeGroupDescription()
            orderDateCountryGroupDescription.PropertyName = "OrderDate"

            Using queryableDataProvider.DeferRefresh()
                queryableDataProvider.RowGroupDescriptions.Add(shipCountryGroupDescription)
                queryableDataProvider.RowGroupDescriptions.Add(freightCountryGroupDescription)
                queryableDataProvider.RowGroupDescriptions.Add(orderDateCountryGroupDescription)
            End Using
            ' << radpivotgrid-populating-with-data-data-queryable-block_5-vb
        End Sub
        Private Sub Test4()
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()

            ' >> radpivotgrid-populating-with-data-data-queryable-block_7-vb
            Dim doubleGroupDescription As QueryableDoubleGroupDescription = New QueryableDoubleGroupDescription()
            doubleGroupDescription.PropertyName = "Freight"
            queryableDataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription)
            ' << radpivotgrid-populating-with-data-data-queryable-block_7-vb
        End Sub
        Private Sub Test5()
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()

            ' >> radpivotgrid-populating-with-data-data-queryable-block_9-vb
            Dim freightAggregateDescription = New QueryablePropertyAggregateDescription()
            freightAggregateDescription.PropertyName = "Freight"
            freightAggregateDescription.StringFormat = "C"
            freightAggregateDescription.AggregateFunction = QueryableAggregateFunction.Max

            Dim shipViaAggregateDescription = New QueryablePropertyAggregateDescription()
            freightAggregateDescription.PropertyName = "ShipVia"


            Using queryableDataProvider.DeferRefresh()
                queryableDataProvider.AggregateDescriptions.Add(freightAggregateDescription)
                queryableDataProvider.AggregateDescriptions.Add(shipViaAggregateDescription)
            End Using
            ' << radpivotgrid-populating-with-data-data-queryable-block_9-vb
        End Sub


        ' >> radpivotgrid-populating-with-data-data-queryable-block_11-vb
        Private Sub QueryableDataProvider_PrepareDescriptionForField(sender As Object, e As Telerik.Pivot.Core.PrepareDescriptionForFieldEventArgs)
            Dim description = TryCast(e.Description, QueryablePropertyAggregateDescription)
            If description IsNot Nothing Then
                description.IgnoreNullValues = True
            End If
        End Sub
        ' << radpivotgrid-populating-with-data-data-queryable-block_11-vb

        Private Sub Test6()
            Dim queryableDataProvider As QueryableDataProvider = New QueryableDataProvider()
            ' >> radpivotgrid-populating-with-data-data-queryable-block_13-vb
            Dim freightFilterDescription = New QueryablePropertyFilterDescription()
            freightFilterDescription.PropertyName = "Freight"
            Dim intervalCondition = New QueryableIntervalCondition()
            intervalCondition.From = 10
            intervalCondition.To = 200
            freightFilterDescription.Condition = intervalCondition

            queryableDataProvider.FilterDescriptions.Add(freightFilterDescription)
            ' << radpivotgrid-populating-with-data-data-queryable-block_13-vb
        End Sub
    End Class
End Namespace
