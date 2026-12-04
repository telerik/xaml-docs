Imports System.Windows
Imports Telerik.Windows.Data
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingAggregates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-grouping-aggregates-example_2_defining_a_groupdescriptor_with_aggregatefunction_programmatically-vb
            Dim f As CountFunction = New CountFunction()
            f.Caption = "Entries Count: "
            Dim countryDescriptor As GroupDescriptor = New GroupDescriptor()
            countryDescriptor.Member = "Country"
            countryDescriptor.SortDirection = ListSortDirection.Ascending
            countryDescriptor.AggregateFunctions.Add(f)
            Me.radGridView.GroupDescriptors.Add(countryDescriptor)
            ' << radgridview-grouping-aggregates-example_2_defining_a_groupdescriptor_with_aggregatefunction_programmatically-vb
        End Sub

        Public Sub DummyMethod()
            ' >> radgridview-grouping-aggregates-example_4_defining_a_groupdescriptor_with_multiple_aggregatefunctions_programmatically-vb
            Dim f As CountFunction = New CountFunction()
            f.Caption = "Entries Count: "
            Dim f1 As FirstFunction = New FirstFunction()
            f.Caption = "FirstEntry: "
            Dim countryDescriptor As GroupDescriptor = New GroupDescriptor()
            countryDescriptor.Member = "Country"
            countryDescriptor.SortDirection = ListSortDirection.Ascending
            countryDescriptor.AggregateFunctions.Add(f)
            countryDescriptor.AggregateFunctions.Add(f1)
            Me.radGridView.GroupDescriptors.Add(countryDescriptor)
            ' << radgridview-grouping-aggregates-example_4_defining_a_groupdescriptor_with_multiple_aggregatefunctions_programmatically-vb
        End Sub
    End Class
End Namespace
