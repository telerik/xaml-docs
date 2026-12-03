using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Data.CardView;
using Telerik.Windows.Controls.Data.DataForm;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radcardview-events-block_1-cs
        private void RadCardView_AutoGeneratingDataFieldDescriptor(object sender, CardViewAutoGeneratingDataFieldDescriptorEventArgs e)
        {
            bool isCanceled = e.Cancel;
            CardDataFieldDescriptor dataFieldDescritor = e.DataFieldDescriptor;
            ItemPropertyInfo propertyInfo = e.ItemPropertyInfo;
        }
        // << radcardview-events-block_1-cs

        // >> radcardview-events-block_2-cs
        private void RadCardView_CardDataFieldPreparedEditor(object sender, Telerik.Windows.Controls.Data.CardView.CardDataFieldPreparedEditorEventArgs e)
        {
            RadCardViewItem card = e.CardViewItem;
            DataFormDataField dataField = e.DataField;
            FrameworkElement editor = e.Editor;
        }
        // << radcardview-events-block_2-cs

        // >> radcardview-events-block_3-cs
        private void RadCardView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            IList addedItems = e.AddedItems;
            IList removedItems = e.RemovedItems;
        }
        // << radcardview-events-block_3-cs

        // >> radcardview-events-block_4-cs
        private void RadCardView_CardBeginningEdit(object sender, Telerik.Windows.Controls.Data.CardView.CardViewItemCancelEventArgs e)
        {
            bool isCanceled = e.Cancel;
            RadCardViewItem card = e.CardViewItem;
        }
        // << radcardview-events-block_4-cs

        // >> radcardview-events-block_5-cs
        private void RadCardView_CardEditEnding(object sender, Telerik.Windows.Controls.Data.CardView.CardViewEditEndingEventArgs e)
        {
            bool isCanceled = e.Cancel;
            RadCardViewItem card = e.CardViewItem;
            EditAction editAction = e.EditAction;
        }
        // << radcardview-events-block_5-cs

        // >> radcardview-events-block_6-cs
        private void RadCardView_CardEditEnded(object sender, CardViewEditEndedEventArgs e)
        {
            RadCardViewItem card = e.CardViewItem;
            EditAction editAction = e.EditAction;
        }
        // << radcardview-events-block_6-cs

        // >> radcardview-events-block_7-cs
        private void RadCardView_CardDataFieldBeginningEdit(object sender, Telerik.Windows.Controls.Data.CardView.CardDataFieldCancelEventArgs e)
        {
            bool isCanceled = e.Cancel;
            RadCardViewItem card = e.CardViewItem;
            DataFormDataField dataField = e.DataField;
        }
        // << radcardview-events-block_7-cs

        // >> radcardview-events-block_8-cs
        private void RadCardView_CardDataFieldEditEnded(object sender, Telerik.Windows.Controls.Data.CardView.CardDataFieldEditEndedEventArgs e)
        {
            RadCardViewItem card = e.CardViewItem;
            DataFormDataField dataField = e.DataField;
            EditAction editAction = e.EditAction;
            object oldValue = e.OldValue;
            object newValue = e.NewValue;
        }
        // << radcardview-events-block_8-cs

        // >> radcardview-events-block_9-cs
        private void RadCardView_CardValidating(object sender, Telerik.Windows.Controls.Data.CardView.CardViewItemCancelEventArgs e)
        {
            bool isCanceled = e.Cancel;
            RadCardViewItem card = e.CardViewItem;
        }
        // << radcardview-events-block_9-cs

        // >> radcardview-events-block_10-cs
        private void RadCardView_CardDataFieldValidating(object sender, Telerik.Windows.Controls.Data.CardView.CardDataFieldValidatingEventArgs e)
        {
            bool isValid = e.IsValid;
            RadCardViewItem card = e.CardViewItem;
            DataFormDataField dataField = e.DataField;
            IEnumerable<System.Windows.Controls.ValidationResult> results = e.ValidationResults;
        }
        // << radcardview-events-block_10-cs

        // >> radcardview-events-block_11-cs
        private void RadCardView_CardDataFieldValidated(object sender, Telerik.Windows.Controls.Data.CardView.CardDataFieldValidatedEventArgs e)
        {
            RadCardViewItem card = e.CardViewItem;
            DataFormDataField dataField = e.DataField;
            IEnumerable<System.Windows.Controls.ValidationResult> results = e.ValidationResults;
        }
        // << radcardview-events-block_11-cs

        // >> radcardview-events-block_12-cs
        private void RadCardView_FieldFilterEditorCreated(object sender, Telerik.Windows.Controls.Data.CardView.CardViewFilterEditorCreatedEventArgs e)
        {
            FrameworkElement editor = e.Editor;
            CardDataFieldDescriptor dataFieldDescritor = e.CardDataFieldDescriptor;
        }
        // << radcardview-events-block_12-cs

        // >> radcardview-events-block_13-cs
        private void RadCardView_Filtering(object sender, Telerik.Windows.Controls.Data.CardView.CardViewFilteringEventArgs e)
        {
            bool isCanceled = e.Cancel;
            IEnumerable<IFilterDescriptor> addedDescriptors = e.Added;
            IEnumerable<IFilterDescriptor> removedDescriptors = e.Removed;
            ICardDataFieldFilterDescriptor dataFieldFilterDescritor = e.CardDataFieldFilterDescriptor;
        }
        // << radcardview-events-block_13-cs

        // >> radcardview-events-block_14-cs
        private void RadCardView_Filtered(object sender, CardViewFilteredEventArgs e)
        {
            IEnumerable<IFilterDescriptor> addedDescriptors = e.Added;
            IEnumerable<IFilterDescriptor> removedDescriptors = e.Removed;
            ICardDataFieldFilterDescriptor dataFieldFilterDescritor = e.CardDataFieldFilterDescriptor;
        }
        // << radcardview-events-block_14-cs

        // >> radcardview-events-block_15-cs
        private void RadCardView_FilterOperatorsLoading(object sender, FilterOperatorsLoadingEventArgs e)
        {
            RemoveOnlyCollection<FilterOperator> availableOperators = e.AvailableOperators;
            CardDataFieldDescriptor dataFieldDescritor = e.CardDataFieldDescriptor;
            FilterOperator? operator1 = e.DefaultOperator1;
            FilterOperator? operator2 = e.DefaultOperator2;
        }
        // << radcardview-events-block_15-cs

        // >> radcardview-events-block_16-cs
        private void RadCardView_DistinctValuesLoading(object sender, CardViewDistinctValuesLoadingEventArgs e)
        {
            bool isCanceled = e.Cancel;
            CardDataFieldDescriptor dataFieldDescritor = e.CardDataFieldDescriptor;
            IEnumerable distinctValuesSource = e.ItemsSource;
        }
        // << radcardview-events-block_16-cs

        // >> radcardview-events-block_17-cs
        private void RadCardView_Sorting(object sender, CardViewSortingEventArgs e)
        {
            bool isCanceled = e.Cancel;
            CardDataFieldDescriptor dataFieldDescritor = e.DataFieldDescriptor;
            bool isMultipleSorting = e.IsMultipleDataFieldDescriptorSorting;
            SortingState previousSortingState = e.OldSortingState;
            SortingState newSortingState = e.NewSortingState;
        }
        // << radcardview-events-block_17-cs

        // >> radcardview-events-block_18-cs
        private void RadCardView_Sorted(object sender, CardViewSortedEventArgs e)
        {
            CardDataFieldDescriptor dataFieldDescritor = e.DataFieldDescriptor;
        }
        // << radcardview-events-block_18-cs

        // >> radcardview-events-block_19-cs
        private void RadCardView_Grouping(object sender, CardViewGroupingEventArgs e)
        {
            bool isCanceled = e.Cancel;
            CardViewGroupingEventAction action = e.Action;
            IGroupDescriptor groupDescriptor = e.GroupDescriptor;
            int? groupDescriptorPosition = e.Index;
        }
        // << radcardview-events-block_19-cs

        // >> radcardview-events-block_20-cs
        private void RadCardView_Grouped(object sender, CardViewGroupedEventArgs e)
        {
            CardViewGroupingEventAction action = e.Action;
            IGroupDescriptor groupDescriptor = e.GroupDescriptor;
        }
        // << radcardview-events-block_20-cs
    }
}