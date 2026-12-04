Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Data.CardView

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcardview-events-block_1-vb
        Private Sub RadCardView_AutoGeneratingDataFieldDescriptor(sender As Object, e As CardViewAutoGeneratingDataFieldDescriptorEventArgs)
            Dim isCanceled = e.Cancel
            Dim dataFieldDescritor = e.DataFieldDescriptor
            Dim propertyInfo = e.ItemPropertyInfo
        End Sub
        ' << radcardview-events-block_1-vb

        ' >> radcardview-events-block_2-vb
        Private Sub RadCardView_CardDataFieldPreparedEditor(sender As Object, e As CardDataFieldPreparedEditorEventArgs)
            Dim card = e.CardViewItem
            Dim dataField = e.DataField
            Dim editor = e.Editor
        End Sub
        ' << radcardview-events-block_2-vb

        ' >> radcardview-events-block_3-vb
        Private Sub RadCardView_SelectionChanged(sender As Object, e As Controls.SelectionChangedEventArgs)
            Dim addedItems = e.AddedItems
            Dim removedItems = e.RemovedItems
        End Sub
        ' << radcardview-events-block_3-vb

        ' >> radcardview-events-block_4-vb
        Private Sub RadCardView_CardBeginningEdit(sender As Object, e As CardViewItemCancelEventArgs)
            Dim isCanceled = e.Cancel
            Dim card = e.CardViewItem
        End Sub
        ' << radcardview-events-block_4-vb

        ' >> radcardview-events-block_5-vb
        Private Sub RadCardView_CardEditEnding(sender As Object, e As CardViewEditEndingEventArgs)
            Dim isCanceled = e.Cancel
            Dim card = e.CardViewItem
            Dim editAction = e.EditAction
        End Sub
        ' << radcardview-events-block_5-vb

        ' >> radcardview-events-block_6-vb
        Private Sub RadCardView_CardEditEnded(sender As Object, e As CardViewEditEndedEventArgs)
            Dim card = e.CardViewItem
            Dim editAction = e.EditAction
        End Sub
        ' << radcardview-events-block_6-vb

        ' >> radcardview-events-block_7-vb
        Private Sub RadCardView_CardDataFieldBeginningEdit(sender As Object, e As CardDataFieldCancelEventArgs)
            Dim isCanceled = e.Cancel
            Dim card = e.CardViewItem
            Dim dataField = e.DataField
        End Sub
        ' << radcardview-events-block_7-vb

        ' >> radcardview-events-block_8-vb
        Private Sub RadCardView_CardDataFieldEditEnded(sender As Object, e As CardDataFieldEditEndedEventArgs)
            Dim card = e.CardViewItem
            Dim dataField = e.DataField
            Dim editAction = e.EditAction
            Dim oldValue = e.OldValue
            Dim newValue = e.NewValue
        End Sub
        ' << radcardview-events-block_8-vb

        ' >> radcardview-events-block_9-vb
        Private Sub RadCardView_CardValidating(sender As Object, e As CardViewItemCancelEventArgs)
            Dim isCanceled = e.Cancel
            Dim card = e.CardViewItem
        End Sub
        ' << radcardview-events-block_9-vb

        ' >> radcardview-events-block_10-vb
        Private Sub RadCardView_CardDataFieldValidating(sender As Object, e As CardDataFieldValidatingEventArgs)
            Dim isValid = e.IsValid
            Dim card = e.CardViewItem
            Dim dataField = e.DataField
            Dim results = e.ValidationResults
        End Sub
        ' << radcardview-events-block_10-vb

        ' >> radcardview-events-block_11-vb
        Private Sub RadCardView_CardDataFieldValidated(sender As Object, e As CardDataFieldValidatedEventArgs)
            Dim card = e.CardViewItem
            Dim dataField = e.DataField
            Dim results = e.ValidationResults
        End Sub
        ' << radcardview-events-block_11-vb

        ' >> radcardview-events-block_12-vb
        Private Sub RadCardView_FieldFilterEditorCreated(sender As Object, e As CardViewFilterEditorCreatedEventArgs)
            Dim editor = e.Editor
            Dim dataFieldDescritor = e.CardDataFieldDescriptor
        End Sub
        ' << radcardview-events-block_12-vb

        ' >> radcardview-events-block_13-vb
        Private Sub RadCardView_Filtering(sender As Object, e As CardViewFilteringEventArgs)
            Dim isCanceled = e.Cancel
            Dim addedDescriptors = e.Added
            Dim removedDescriptors = e.Removed
            Dim dataFieldFilterDescritor = e.CardDataFieldFilterDescriptor
        End Sub
        ' << radcardview-events-block_13-vb

        ' >> radcardview-events-block_14-vb
        Private Sub RadCardView_Filtered(sender As Object, e As CardViewFilteredEventArgs)
            Dim addedDescriptors = e.Added
            Dim removedDescriptors = e.Removed
            Dim dataFieldFilterDescritor = e.CardDataFieldFilterDescriptor
        End Sub
        ' << radcardview-events-block_14-vb

        ' >> radcardview-events-block_15-vb
        Private Sub RadCardView_FilterOperatorsLoading(sender As Object, e As FilterOperatorsLoadingEventArgs)
            Dim availableOperators = e.AvailableOperators
            Dim dataFieldDescritor = e.CardDataFieldDescriptor
            Dim operator1 = e.DefaultOperator1
            Dim operator2 = e.DefaultOperator2
        End Sub
        ' << radcardview-events-block_15-vb

        ' >> radcardview-events-block_16-vb
        Private Sub RadCardView_DistinctValuesLoading(sender As Object, e As CardViewDistinctValuesLoadingEventArgs)
            Dim isCanceled = e.Cancel
            Dim dataFieldDescritor = e.CardDataFieldDescriptor
            Dim distinctValuesSource = e.ItemsSource
        End Sub
        ' << radcardview-events-block_16-vb

        ' >> radcardview-events-block_17-vb
        Private Sub RadCardView_Sorting(sender As Object, e As CardViewSortingEventArgs)
            Dim isCanceled = e.Cancel
            Dim dataFieldDescritor = e.DataFieldDescriptor
            Dim isMultipleSorting = e.IsMultipleDataFieldDescriptorSorting
            Dim previousSortingState = e.OldSortingState
            Dim newSortingState = e.NewSortingState
        End Sub
        ' << radcardview-events-block_17-vb

        ' >> radcardview-events-block_18-vb
        Private Sub RadCardView_Sorted(sender As Object, e As CardViewSortedEventArgs)
            Dim dataFieldDescritor = e.DataFieldDescriptor
        End Sub
        ' << radcardview-events-block_18-vb

        ' >> radcardview-events-block_19-vb
        Private Sub RadCardView_Grouping(sender As Object, e As CardViewGroupingEventArgs)
            Dim isCanceled = e.Cancel
            Dim action = e.Action
            Dim groupDescriptor = e.GroupDescriptor
            Dim groupDescriptorPosition = e.Index
        End Sub
        ' << radcardview-events-block_19-vb

        ' >> radcardview-events-block_20-vb
        Private Sub RadCardView_Grouped(sender As Object, e As CardViewGroupedEventArgs)
            Dim action = e.Action
            Dim groupDescriptor = e.GroupDescriptor
        End Sub
        ' << radcardview-events-block_20-vb
    End Class
End Namespace
