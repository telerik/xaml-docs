Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Data
Imports Telerik.Windows.Data
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FilteringProgrammaticFiltering
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()
        Private clubsSource As IEnumerable(Of Club) = Club.GetClubs()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_1-vb
        Private Sub VirtualGrid_DataMemberNeeded(sender As Object, e As DataMemberEventArgs)
            If e.ColumnIndex = 0 Then
                e.IsFilterable = True
                e.DataType = GetType(String)
                e.MemberName = "Name"
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_1-vb

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_2-vb
        Private Sub VirtualGrid_DistinctValuesLoading(sender As Object, e As DistinctValuesLoadingEventArgs)
            If e.ColumnIndex = 0 Then
                e.ItemsSource = New List(Of String)() From {
                    "Chelsea",
                    "Liverpool",
                    "Arsenal"
                }
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_2-vb

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_3-vb
        Private Sub VirtualGrid_FilterOperatorsLoading(sender As Object, e As FilterOperatorsLoadingEventArgs)
            If e.ColumnIndex = 0 Then
                e.DefaultOperator1 = FilterOperator.Contains
                e.DefaultOperator2 = FilterOperator.DoesNotContain
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_3-vb

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_4-vb
        Private Sub VirtualGrid_FieldFilterEditorCreated(sender As Object, e As FieldFilterEditorCreatedEventArgs)
            If e.ColumnIndex = 0 Then
                Dim editor = New RadWatermarkTextBox()
                editor.WatermarkContent = "Enter value"

                Dim editorBinding As Binding = New Binding("Value") With {
                    .UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                }
                BindingOperations.SetBinding(editor, Controls.TextBox.TextProperty, editorBinding)

                e.Editor = editor
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_4-vb

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_5-vb
        Private Sub VirtualGrid_FilterDescriptorsPreparing(sender As Object, e As FilteringEventArgs)
            If e.ColumnIndex = 0 Then
                e.Cancel = True
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_5-vb

        ' >> radvirtualgrid-filtering-programmatic-filtering-block_6-vb
        Private Sub VirtualGrid_FilterDescriptorsPrepared(sender As Object, e As FilteredEventArgs)
            If e.ColumnIndex = 0 Then
                Dim compositeFilterDescriptorCollection As CompositeFilterDescriptorCollection = New CompositeFilterDescriptorCollection()
                compositeFilterDescriptorCollection.Add(e.ColumnFilterDescriptor)
                Dim clubs = Queryable.AsQueryable(clubsSource).Where(compositeFilterDescriptorCollection).ToIList()
                VirtualGrid.InitialRowCount = clubs.Count
            End If
        End Sub
        ' << radvirtualgrid-filtering-programmatic-filtering-block_6-vb

    End Class
End Namespace
