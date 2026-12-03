Imports System.Windows
Imports Telerik.Pivot.Queryable
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryableSorting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private Sub Test1()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_2-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            shipCountryGroupDescription.SortOrder = SortOrder.Ascending

            Dim freightCountryGroupDescription = New QueryableDoubleGroupDescription()
            freightCountryGroupDescription.PropertyName = "ShipCountry"
            freightCountryGroupDescription.SortOrder = SortOrder.Descending

            Dim orderDateCountryGroupDescription = New QueryableDateTimeGroupDescription()
            orderDateCountryGroupDescription.PropertyName = "OrderDate"
            orderDateCountryGroupDescription.SortOrder = SortOrder.Ascending
            ' << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_2-vb
        End Sub
        Private Sub Test2()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_4-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            shipCountryGroupDescription.SortOrder = SortOrder.None

            Dim freightCountryGroupDescription = New QueryableDoubleGroupDescription()
            freightCountryGroupDescription.PropertyName = "ShipCountry"
            freightCountryGroupDescription.SortOrder = SortOrder.None

            Dim orderDateCountryGroupDescription = New QueryableDateTimeGroupDescription()
            orderDateCountryGroupDescription.PropertyName = "OrderDate"
            orderDateCountryGroupDescription.SortOrder = SortOrder.None
            ' << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_4-vb
        End Sub
        Private Sub Test3()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_6-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            shipCountryGroupDescription.SortOrder = SortOrder.Ascending
            shipCountryGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 0
            }

            Dim freightCountryGroupDescription = New QueryableDoubleGroupDescription()
            freightCountryGroupDescription.PropertyName = "Freight"
            freightCountryGroupDescription.SortOrder = SortOrder.Descending
            freightCountryGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 1
            }

            Dim orderDateCountryGroupDescription = New QueryableDateTimeGroupDescription()
            orderDateCountryGroupDescription.PropertyName = "OrderDate"
            orderDateCountryGroupDescription.SortOrder = SortOrder.Ascending
            orderDateCountryGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 0
            }
            ' << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_6-vb
        End Sub
    End Class
End Namespace
