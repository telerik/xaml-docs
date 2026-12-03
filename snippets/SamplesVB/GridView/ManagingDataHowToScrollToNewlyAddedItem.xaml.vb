Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Specialized
Imports Microsoft.Xaml.Behaviors
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToScrollToNewlyAddedItem
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-managing-data-how-to-scroll-to-newly-added-item-example_1_the_custom_behavior-vb
        Public Class ScrollToNewItemBehavior
            Inherits Behavior(Of RadGridView)
            Private ReadOnly Property GridView As RadGridView
                Get
                    Return TryCast(AssociatedObject, RadGridView)
                End Get
            End Property

            Protected Overrides Sub OnAttached()
                MyBase.OnAttached()
                AddHandler GridView.Items.CollectionChanged, AddressOf OnCollectionChanged
            End Sub

            Protected Overrides Sub OnDetaching()
                MyBase.OnDetaching()
                RemoveHandler GridView.Items.CollectionChanged, AddressOf OnCollectionChanged
            End Sub

            Private Sub OnCollectionChanged(sender As Object, args As NotifyCollectionChangedEventArgs)
                If args.Action = NotifyCollectionChangedAction.Add Then
                    GridView.ScrollIntoViewAsync(args.NewItems(0), GridView.Columns(0), Nothing)
                End If
            End Sub
        End Class
        ' << radgridview-managing-data-how-to-scroll-to-newly-added-item-example_1_the_custom_behavior-vb

        ' >> radgridview-managing-data-how-to-scroll-to-newly-added-item-example_2_defining_the_attached_property-vb
        Public Class GridViewAttachedProperties
            Public Shared Function GetScrollToNewItem(obj As DependencyObject) As Boolean
                Return obj.GetValue(ScrollToNewItemProperty)
            End Function

            Public Shared Sub SetScrollToNewItem(obj As DependencyObject, value As Boolean)
                obj.SetValue(ScrollToNewItemProperty, value)
            End Sub

            Public Shared ReadOnly ScrollToNewItemProperty As DependencyProperty = DependencyProperty.RegisterAttached("ScrollToNewItem", GetType(Boolean), GetType(GridViewAttachedProperties), New PropertyMetadata(False, AddressOf OnScrollNewItemIntoViewChanged))

            Private Shared Sub OnScrollNewItemIntoViewChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
                Dim gridView = TryCast(d, RadGridView)
                If gridView IsNot Nothing Then
                    Dim scrollToNewItem = GetScrollToNewItem(d)
                    Dim behaviors = Interaction.GetBehaviors(d)
                    Dim scrollToNewItemBehavior = behaviors.SingleOrDefault(Function(x) TypeOf x Is ScrollToNewItemBehavior)

                    If scrollToNewItemBehavior IsNot Nothing AndAlso Not scrollToNewItem Then
                        behaviors.Remove(scrollToNewItemBehavior)
                    ElseIf scrollToNewItemBehavior Is Nothing AndAlso scrollToNewItem Then
                        scrollToNewItemBehavior = New ScrollToNewItemBehavior()
                        behaviors.Add(scrollToNewItemBehavior)
                    End If
                End If
            End Sub
        End Class
        ' << radgridview-managing-data-how-to-scroll-to-newly-added-item-example_2_defining_the_attached_property-vb
    End Class
End Namespace
