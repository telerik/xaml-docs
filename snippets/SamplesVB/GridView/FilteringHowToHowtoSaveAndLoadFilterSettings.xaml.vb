Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoSaveAndLoadFilterSettings
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_1-vb
        Public Class FilterDescriptorProxy
            Public Property [Operator] As Telerik.Windows.Data.FilterOperator
            Public Property Value As Object
            Public Property IsCaseSensitive As Boolean
        End Class

        Public Class FilterSetting
            Public Property ColumnUniqueName As String
            Public SelectedDistinctValues As List(Of Object) = New List(Of Object)()
            Public Property Filter1 As FilterDescriptorProxy
            Public Property FieldFilterLogicalOperator As Telerik.Windows.Data.FilterCompositionLogicalOperator
            Public Property Filter2 As FilterDescriptorProxy
        End Class
        ' << radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_1-vb

        ' >> radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_2-vb
        Public Shared Function SaveColumnFilters(grid As Telerik.Windows.Controls.GridView.GridViewDataControl) As IEnumerable(Of FilterSetting)
            Dim settings As IList(Of FilterSetting) = New List(Of FilterSetting)()

            For Each descriptor In grid.FilterDescriptors
                Dim columnFilter As Telerik.Windows.Controls.GridView.IColumnFilterDescriptor = TryCast(descriptor, Telerik.Windows.Controls.GridView.IColumnFilterDescriptor)
                If columnFilter IsNot Nothing Then
                    Dim setting As FilterSetting = New FilterSetting()

                    setting.ColumnUniqueName = columnFilter.Column.UniqueName

                    setting.SelectedDistinctValues.AddRange(columnFilter.DistinctFilter.DistinctValues)

                    If columnFilter.FieldFilter.Filter1.IsActive Then
                        setting.Filter1 = New FilterDescriptorProxy()
                        setting.Filter1.Operator = columnFilter.FieldFilter.Filter1.Operator
                        setting.Filter1.Value = columnFilter.FieldFilter.Filter1.Value
                        setting.Filter1.IsCaseSensitive = columnFilter.FieldFilter.Filter1.IsCaseSensitive
                    End If

                    setting.FieldFilterLogicalOperator = columnFilter.FieldFilter.LogicalOperator

                    If columnFilter.FieldFilter.Filter2.IsActive Then
                        setting.Filter2 = New FilterDescriptorProxy()
                        setting.Filter2.Operator = columnFilter.FieldFilter.Filter2.Operator
                        setting.Filter2.Value = columnFilter.FieldFilter.Filter2.Value
                        setting.Filter2.IsCaseSensitive = columnFilter.FieldFilter.Filter2.IsCaseSensitive
                    End If

                    settings.Add(setting)
                End If
            Next

            Return settings
        End Function

        Public Shared Sub LoadColumnFilters(grid As Telerik.Windows.Controls.GridView.GridViewDataControl, savedSettings As IEnumerable(Of FilterSetting))
            grid.FilterDescriptors.SuspendNotifications()

            For Each setting In savedSettings
                Dim column = grid.Columns(setting.ColumnUniqueName)

                Dim columnFilter = column.ColumnFilterDescriptor

                For Each distinctValue In setting.SelectedDistinctValues
                    columnFilter.DistinctFilter.AddDistinctValue(distinctValue)
                Next

                If setting.Filter1 IsNot Nothing Then
                    columnFilter.FieldFilter.Filter1.Operator = setting.Filter1.Operator
                    columnFilter.FieldFilter.Filter1.Value = setting.Filter1.Value
                    columnFilter.FieldFilter.Filter1.IsCaseSensitive = setting.Filter1.IsCaseSensitive
                End If

                columnFilter.FieldFilter.LogicalOperator = setting.FieldFilterLogicalOperator

                If setting.Filter2 IsNot Nothing Then
                    columnFilter.FieldFilter.Filter2.Operator = setting.Filter2.Operator
                    columnFilter.FieldFilter.Filter2.Value = setting.Filter2.Value
                    columnFilter.FieldFilter.Filter2.IsCaseSensitive = setting.Filter2.IsCaseSensitive
                End If
            Next

            grid.FilterDescriptors.ResumeNotifications()
        End Sub
        ' << radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_2-vb

        ' >> radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_3-vb
        Private serializedSettings As IEnumerable(Of FilterSetting)

        Private Sub OnSaveButtonClick(sender As Object, e As RoutedEventArgs)
            Dim savedSettings = SaveColumnFilters(radGridView)

            ' You can serialize the saved settings in any way that you like from here on.
            serializedSettings = savedSettings
        End Sub

        Private Sub OnLoadButtonClick(sender As Object, e As RoutedEventArgs)
            ' You should deserialize the settings from where you have serialized them.
            Dim savedSettings = serializedSettings

            LoadColumnFilters(radGridView, savedSettings)
        End Sub
        ' << radgridview-filtering-how-to-howto-save-and-load-filter-settings-block_3-vb
    End Class
End Namespace
