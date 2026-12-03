Imports System.Windows
Imports System.Windows.Controls
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class MainPage
        Inherits Window
        ' >> dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_2-vb
        Public Sub New()
            Me.InitializeComponent()
            DataContext = New ObservableCollection(Of String)(From c In Enumerable.Range(0, 10) Select "Item" & c.ToString())
            Call DragDropManager.AddDragInitializeHandler(Me.SampleListBox, New DragInitializeEventHandler(AddressOf OnDragInitialize))
        End Sub
        ' << dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_2-vb

        ' >> dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_3-vb
        Private Sub OnDragInitialize(sender As Object, args As DragInitializeEventArgs)
            args.Data = CType(args.OriginalSource, FrameworkElement).DataContext
            args.DragVisual = New ContentControl With {
                .ContentTemplate = TryCast(Me.LayoutRoot.Resources("ItemTemplate"), DataTemplate),
                .Content = args.Data
            }
            args.AllowedEffects = DragDropEffects.All
            args.Handled = True
        End Sub
        ' << dragdropmanager-how-to-dragdrompmanager-howto-set-drag-visual-block_3-vb

    End Class
End Namespace
