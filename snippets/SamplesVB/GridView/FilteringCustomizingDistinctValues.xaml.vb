Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringCustomizingDistinctValues
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-customizing-distinct-values-setting_up_the_distinct_filter_to_show_case_insensitive_values-vb
        Private Sub RadGridView_Filtered(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewFilteredEventArgs)
            Dim descriptors = e.ColumnFilterDescriptor.DistinctFilter.FilterDescriptors
            For Each descriptor In descriptors
                descriptor.IsCaseSensitive = False
            Next
        End Sub

        Private Sub RadGridView_DistinctValuesLoading(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
            Dim gridView = CType(sender, RadGridView)
            e.ItemsSource = gridView.GetDistinctValues(e.Column, False).OfType(Of String)().[Select](Function(x) x.ToLower()).Distinct()
        End Sub
        ' << radgridview-filtering-customizing-distinct-values-setting_up_the_distinct_filter_to_show_case_insensitive_values-vb

        ' >> radgridview-filtering-customizing-distinct-values-creating_a_custom_column_and_overridding_the_filteringdisplayfunc-vb
        Public Class CustomGridViewDataColumn
            Inherits GridViewDataColumn
            Private filteringDisplayFuncField As Func(Of Object, Object)

            Public Sub New()
                filteringDisplayFuncField = AddressOf GetDistinctValueDisplayObject
            End Sub

            Private Function GetDistinctValueDisplayObject(arg As Object) As Object
                ' the "arg" object is the raw data value of the cell 
                Dim isEmployed As Boolean = arg
                Return If(isEmployed, "Is employed", "Is not employed")

                ' you can return also a UIElement here if you need more custom visualization
            End Function

            Protected Overrides ReadOnly Property FilteringDisplayFunc As Func(Of Object, Object)
                Get
                    Return filteringDisplayFuncField
                End Get
            End Property
        End Class
        ' << radgridview-filtering-customizing-distinct-values-creating_a_custom_column_and_overridding_the_filteringdisplayfunc-vb

        Public Class DummyClass1
            ' >> radgridview-filtering-customizing-distinct-values-using_the_distinctvaluesloading_event-vb
            Private Sub RadGridView_DistinctValuesLoading(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
                e.ItemsSource = New List(Of String)() From {
                    "Value 1",
                    "Value 2",
                    "Value 3"
                }
            End Sub
            ' << radgridview-filtering-customizing-distinct-values-using_the_distinctvaluesloading_event-vb
        End Class

        Public Class DummyClass2
            ' >> radgridview-filtering-customizing-distinct-values-using_the_second_overload_of_the_getdistinctvalues_method_to_change_the_default_distinct_values_limit-vb
            Private Sub RadGridView_DistinctValuesLoading(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
                Dim gridView = CType(sender, RadGridView)
                Dim shouldIncludeFilteredOutItems = False

                ' this call will return the first 15 distinct values regardless of their actual count in the data source
                e.ItemsSource = gridView.GetDistinctValues(e.Column, shouldIncludeFilteredOutItems, 15)
            End Sub
            ' << radgridview-filtering-customizing-distinct-values-using_the_second_overload_of_the_getdistinctvalues_method_to_change_the_default_distinct_values_limit-vb
        End Class

        Public Class DummyClass3
            ' >> radgridview-filtering-customizing-distinct-values-using_the_default_overload_of_the_getdistinctvalues_method-vb
            Private Sub RadGridView_DistinctValuesLoading(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
                Dim gridView = CType(sender, RadGridView)
                Dim shouldIncludeFilteredOutItems = False

                ' this call will return the first 1000 distinct values regardless of their actual count in the data source
                e.ItemsSource = gridView.GetDistinctValues(e.Column, shouldIncludeFilteredOutItems)
            End Sub
            ' << radgridview-filtering-customizing-distinct-values-using_the_default_overload_of_the_getdistinctvalues_method-vb
        End Class
    End Class



End Namespace
