Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.ComponentModel
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringCustomFilteringControls
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub OnClear(sender As Object, e As RoutedEventArgs)
        End Sub

        Private Sub OnFilter(sender As Object, e As RoutedEventArgs)
        End Sub
    End Class

    ' >> radgridview-filtering-custom-filtering-controls-the_example_in_this_article_produces_the_following_result-vb
    ''' <summary>
    ''' Provides functionality required by all filtering components.
    ''' </summary>
    Public Interface IFilteringControl
        ''' <summary>
        ''' Prepares the component for the column it will service.
        ''' </summary>
        ''' <paramname="column">The column to prepare for.</param>
        Sub Prepare(column As GridViewColumn)

        ''' <summary>
        ''' Gets a value indicating whether the filtering is active.
        ''' </summary>
        Property IsActive As Boolean
    End Interface
    ' << radgridview-filtering-custom-filtering-controls-the_example_in_this_article_produces_the_following_result-vb


    Public Partial Class FromDateToDateFilterControl
        Friend Property fromDatePicker As RadDatePicker
        Friend Property toDatePicker As RadDatePicker

        Public Sub InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-filtering-custom-filtering-controls-the_example_in_this_article_produces_the_following_result-vb
    ''' <summary>
    ''' FromDateToDateFilterControl
    ''' </summary>
    Public Partial Class FromDateToDateFilterControl
        Inherits Controls.UserControl
        Implements IFilteringControl
        Private column As GridViewBoundColumnBase
        Private compositeFilter As CompositeFilterDescriptor
        Private fromFilter As FilterDescriptor
        Private toFilter As FilterDescriptor

        ''' <summary>
        ''' Gets or sets a value indicating whether the filtering is active.
        ''' </summary>
        Public Property IsActive As Boolean Implements IFilteringControl.IsActive
            Get
                Return GetValue(IsActiveProperty)
            End Get
            Set(value As Boolean)
                SetValue(IsActiveProperty, value)
            End Set
        End Property

        ''' <summary>
        ''' Identifies the <seecref="IsActive"/> dependency property.
        ''' </summary>
        Public Shared ReadOnly IsActiveProperty As DependencyProperty = DependencyProperty.Register("IsActive", GetType(Boolean), GetType(FromDateToDateFilterControl), New PropertyMetadata(False))

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property FromDate As Date
            Get
                Return fromDatePicker.SelectedDate.GetValueOrDefault(Date.MinValue)
            End Get
            Set(value As Date)
                fromDatePicker.SelectedDate = value
            End Set
        End Property

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property ToDate As Date
            Get
                Return toDatePicker.SelectedDate.GetValueOrDefault(Date.MaxValue)
            End Get
            Set(value As Date)
                toDatePicker.SelectedDate = value
            End Set
        End Property

        Public ReadOnly Property FromPicker As RadDatePicker
            Get
                Return fromDatePicker
            End Get
        End Property

        Public ReadOnly Property ToPicker As RadDatePicker
            Get
                Return toDatePicker
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
        End Sub

        Public Sub Prepare(column As GridViewColumn) Implements IFilteringControl.Prepare
            Me.column = TryCast(column, GridViewBoundColumnBase)
            If Me.column Is Nothing Then
                Return
            End If

            If compositeFilter Is Nothing Then
                CreateFilters()
            End If

            fromFilter.Value = FromDate
            toFilter.Value = ToDate
        End Sub

        Private Sub CreateFilters()
            Dim dataMember = column.DataMemberBinding.Path.Path

            compositeFilter = New CompositeFilterDescriptor()

            fromFilter = New FilterDescriptor(dataMember, FilterOperator.IsGreaterThanOrEqualTo, Nothing)
            compositeFilter.FilterDescriptors.Add(fromFilter)

            toFilter = New FilterDescriptor(dataMember, FilterOperator.IsLessThanOrEqualTo, Nothing)
            compositeFilter.FilterDescriptors.Add(toFilter)
        End Sub

        Private Sub OnFilter(sender As Object, e As RoutedEventArgs)
            fromFilter.Value = FromDate
            toFilter.Value = ToDate

            If Not column.DataControl.FilterDescriptors.Contains(compositeFilter) Then
                column.DataControl.FilterDescriptors.Add(compositeFilter)
            End If

            IsActive = True
        End Sub

        Private Sub OnClear(sender As Object, e As RoutedEventArgs)
            If column.DataControl.FilterDescriptors.Contains(compositeFilter) Then
                column.DataControl.FilterDescriptors.Remove(compositeFilter)
            End If

            FromDate = New DateTime(1990, 1, 1)
            ToDate = New DateTime(1995, 1, 1)

            IsActive = False
        End Sub
    End Class
    ' << radgridview-filtering-custom-filtering-controls-the_example_in_this_article_produces_the_following_result-vb
End Namespace
