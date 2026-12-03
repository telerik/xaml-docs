Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Data.DataFilter
Imports System.ComponentModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringFilterEditor
        Inherits Window
        Private gridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-filtering-filter-editor-executing_the_radgridviewcommands_togglefiltereditor_command-vb
            gridView.PendingCommands.Add(RadGridViewCommands.ToggleFilterEditor)
            gridView.ExecutePendingCommand()
            ' << radgridview-filtering-filter-editor-executing_the_radgridviewcommands_togglefiltereditor_command-vb
        End Sub

        ' >> radgridview-filtering-filter-editor-defining_a_handler_property_in_a_view_model-xaml
        Public Property MyEditorCreatedHandler As EventHandler(Of FilterOperatorsLoadingEventArgs)
        ' << radgridview-filtering-filter-editor-defining_a_handler_property_in_a_view_model-xaml

        ' >> radgridview-filtering-filter-editor-assigning_the_handler_objects_in_code_behind-vb
        Private Sub RadGridView_Loaded(sender As Object, e As RoutedEventArgs)
            Dim gridView = CType(sender, RadGridView)
            Dim dataFilterView = gridView.FindChildByType(Of RadDataFilterView)()
            dataFilterView.FilterOperatorsLoadingHandler = New EventHandler(Of FilterOperatorsLoadingEventArgs)(AddressOf OnFilterOperatorsLoading)
            dataFilterView.EditorCreatedHandler = New EventHandler(Of EditorCreatedEventArgs)(AddressOf OnEditorCreated)
            dataFilterView.AutoGeneratingItemPropertyDefinitionHandler = New EventHandler(Of DataFilterAutoGeneratingItemPropertyDefinitionEventArgs)(AddressOf OnAutoGeneratingItemPropertyDefinition)
        End Sub
        ' << radgridview-filtering-filter-editor-assigning_the_handler_objects_in_code_behind-vb

        ' >> radgridview-filtering-filter-editor-defining_event_handlers-vb
        Private Sub OnAutoGeneratingItemPropertyDefinition(sender As Object, e As DataFilterAutoGeneratingItemPropertyDefinitionEventArgs)
            If e.ItemPropertyDefinition.PropertyType Is GetType(Date) Then
                e.Cancel = True
            End If
        End Sub

        Private Sub OnEditorCreated(sender As Object, e As EditorCreatedEventArgs)
            If Equals(e.ItemPropertyDefinition.PropertyName, "MyTitlesCollection") Then
                Dim editor = CType(e.Editor, RadComboBox)
                'editor.ItemsSource = this.GetMyCustomTitlesCollection();
            End If
        End Sub

        Private Sub OnFilterOperatorsLoading(sender As Object, e As FilterOperatorsLoadingEventArgs)
            If e.ItemPropertyDefinition.PropertyType Is GetType(Double) Then
                e.AvailableOperators.RemoveAt(2)
                e.DefaultOperator = Telerik.Windows.Data.FilterOperator.IsEqualTo
            End If

        End Sub
        ' << radgridview-filtering-filter-editor-defining_event_handlers-vb

        Private Class DummyClub
            Inherits ViewModelBase
            Private establishedField As Date

            ' >> radgridview-filtering-filter-editor-using_the_displayname_attribute-vb
            <DisplayName("Est.")>
            Public Property Established As Date
                Get
                    Return establishedField
                End Get
                Set(value As Date)
                    If value <> establishedField Then
                        establishedField = value
                        OnPropertyChanged("Established")
                    End If
                End Set
            End Property
            ' << radgridview-filtering-filter-editor-using_the_displayname_attribute-vb
        End Class

        ' >> radgridview-filtering-filter-editor-using_the_autogeneratingitempropertydefinitionhandler_to_synchronize_the_field_display_name_in_the_raddatafiler_with_the_header_of_the_gridviewcolumn-vb
        Private Sub OnAutoGeneratingPropertyDefinition(sender As Object, e As DataFilterAutoGeneratingItemPropertyDefinitionEventArgs)
            If Equals(e.ItemPropertyDefinition.PropertyName, "MyProperty") Then
                Dim column = gridView.Columns.OfType(Of GridViewBoundColumnBase)().FirstOrDefault(Function(c) Equals(c.DataMemberBinding.Path.Path, e.ItemPropertyDefinition.PropertyName))
                e.ItemPropertyDefinition.DisplayName = column.Header.ToString()
            End If
        End Sub
        ' << radgridview-filtering-filter-editor-using_the_autogeneratingitempropertydefinitionhandler_to_synchronize_the_field_display_name_in_the_raddatafiler_with_the_header_of_the_gridviewcolumn-vb
    End Class
End Namespace
