Imports System.Windows
Imports Telerik.Pivot.Core
Imports System
Imports Telerik.Pivot.Core.Fields
Imports System.Linq

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-events-overview-block_1-vb
        Private Sub OnPrepareDescriptionForField(sender As Object, e As PrepareDescriptionForFieldEventArgs)
            ' Get the current DoubleGroupDescription description.
            Dim doubleGroupDescription = TryCast(e.Description, DoubleGroupDescription)

            If e.DescriptionType = DataProviderDescriptionType.Group AndAlso doubleGroupDescription IsNot Nothing Then
                ' Replace it with PropertyGroupDescription.
                e.Description = New PropertyGroupDescription() With {
                    .PropertyName = doubleGroupDescription.PropertyName
                }
            End If
        End Sub
        ' << radpivotgrid-events-overview-block_1-vb

        ' >> radpivotgrid-events-overview-block_3-vb
        Private Sub OnDataProviderStatusChanged(sender As Object, e As DataProviderStatusChangedEventArgs)
            If e.NewStatus = DataProviderStatus.Ready Then
                Dispatcher.BeginInvoke(New Action(Sub()
                                                      ' Execute custom logic here.
                                                  End Sub))
            End If
        End Sub
        ' << radpivotgrid-events-overview-block_3-vb

        ' >> radpivotgrid-events-overview-block_5-vb
        Private Sub OnGetDescriptionsDataAsyncCompleted(sender As Object, e As GetDescriptionsDataCompletedEventArgs)
            Dim rootItem = e.DescriptionsData.RootFieldInfo
            Dim allContainers = rootItem.Children.ToList()
            rootItem.Children.Clear()

            Dim firstFolder = New ContainerNode("First Folder", ContainerNodeRole.Folder)
            Dim secondFolder = New ContainerNode("Second Folder", ContainerNodeRole.Folder)

            For Each item In allContainers
                If Equals(item.Name, "Product") OrElse Equals(item.Name, "Quantity") Then
                    firstFolder.Children.Add(item)
                ElseIf Equals(item.Name, "Net") OrElse Equals(item.Name, "Promotion") Then
                    secondFolder.Children.Add(item)
                Else
                    rootItem.Children.Add(item)
                End If
            Next

            rootItem.Children.Add(firstFolder)
            rootItem.Children.Add(secondFolder)
        End Sub
        ' << radpivotgrid-events-overview-block_5-vb

    End Class
End Namespace
