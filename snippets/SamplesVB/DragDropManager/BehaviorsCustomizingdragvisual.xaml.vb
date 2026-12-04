Imports System.Windows
Imports System.Linq
Imports Telerik.Windows.DragDrop.Behaviors
Imports DragVisual = Telerik.Windows.DragDrop.DragVisual

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class BehaviorsCustomizingdragvisual
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> dragdropmanager-behaviors-customizingdragvisual-example_1_creating_a_custom_drag_visual_provider-vb
    Public Class CustomDragVisualProvider
        Inherits DependencyObject
        Implements IDragVisualProvider
        Public Shared ReadOnly DraggedItemTemplateProperty As DependencyProperty = DependencyProperty.Register("DraggedItemTemplate", GetType(DataTemplate), GetType(CustomDragVisualProvider), New PropertyMetadata(Nothing))

        Public Property DraggedItemTemplate As DataTemplate
            Get
                Return CType(GetValue(DraggedItemTemplateProperty), DataTemplate)
            End Get
            Set(value As DataTemplate)
                SetValue(DraggedItemTemplateProperty, value)
            End Set
        End Property

        Public Function CreateDragVisual(state As DragVisualProviderState) As FrameworkElement Implements IDragVisualProvider.CreateDragVisual
            Dim visual = New DragVisual()
            visual.Content = state.DraggedItems.OfType(Of Object)().FirstOrDefault()
            visual.ContentTemplate = DraggedItemTemplate
            Return visual
        End Function

        Public Function GetDragVisualOffset(state As DragVisualProviderState) As Point Implements IDragVisualProvider.GetDragVisualOffset
            Return state.RelativeStartPoint
        End Function

        Public Property UseDefaultCursors As Boolean Implements IDragVisualProvider.UseDefaultCursors
    End Class
    ' << dragdropmanager-behaviors-customizingdragvisual-example_1_creating_a_custom_drag_visual_provider-vb

End Namespace
