Imports System.Windows
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderSorting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SortOrderExample()
            ' >> radpivotgrid-features-localdatasourceprovider-sorting-block_2-vb
            Dim propGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propGroupDescription.PropertyName = "Name"
            propGroupDescription.SortOrder = SortOrder.Descending

            Dim doubleGroupDescription As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription.PropertyName = "Price"
            doubleGroupDescription.SortOrder = SortOrder.Ascending

            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.SortOrder = SortOrder.Descending
            ' << radpivotgrid-features-localdatasourceprovider-sorting-block_2-vb
        End Sub

        Private Sub SortOrderNoneExample()
            ' >> radpivotgrid-features-localdatasourceprovider-sorting-block_4-vb
            Dim propGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propGroupDescription.PropertyName = "Name"
            propGroupDescription.SortOrder = SortOrder.None

            Dim doubleGroupDescription As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription.PropertyName = "Price"
            doubleGroupDescription.SortOrder = SortOrder.None

            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.SortOrder = SortOrder.None
            ' << radpivotgrid-features-localdatasourceprovider-sorting-block_4-vb
        End Sub

        Private Sub GrandTotalComparerExample()
            ' >> radpivotgrid-features-localdatasourceprovider-sorting-block_6-vb
            Dim propGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propGroupDescription.PropertyName = "Name"
            propGroupDescription.SortOrder = SortOrder.Descending
            propGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 0
            }

            Dim doubleGroupDescription As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription.PropertyName = "Price"
            doubleGroupDescription.SortOrder = SortOrder.Ascending
            doubleGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 1
            }

            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.SortOrder = SortOrder.Descending
            dateTimeGroupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 0
            }
            ' << radpivotgrid-features-localdatasourceprovider-sorting-block_6-vb
        End Sub

    End Class
End Namespace
