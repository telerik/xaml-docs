Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports System.Collections.Generic
Imports Telerik.Windows.Diagrams.Core
Imports System.Collections.ObjectModel
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRaddiagramsDragDrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-raddiagrams-drag-drop-block_2-vb
            Me.xDiagram.AllowDrop = True
            ' << raddiagram-features-raddiagrams-drag-drop-block_2-vb
        End Sub



        ' >> raddiagram-features-raddiagrams-drag-drop-block_5-vb

        Public Sub AddEventHandler()
            Call DragDropManager.AddDragInitializeHandler(Me.xListBox, New DragInitializeEventHandler(AddressOf OnDragInitialize))
        End Sub

        'ListBox OnDragInitialize method implementation
        Private Sub OnDragInitialize(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All
            Dim draggedShape As RadDiagramShape = TryCast(TryCast(args.OriginalSource, ListBoxItem).Content, RadDiagramShape)
            Dim shapes As List(Of RadDiagramShape) = New List(Of RadDiagramShape)()
            shapes.Add(draggedShape)
            Dim serializaedInfo = SerializationService.Default.SerializeItems(shapes)
            args.Data = serializaedInfo
        End Sub
        ' << raddiagram-features-raddiagrams-drag-drop-block_5-vb

        ' >> raddiagram-features-raddiagrams-drag-drop-block_7-vb
        Public Sub DragDropExample()
            Me.InitializeComponent()
            Call DragDropManager.AddDragInitializeHandler(Me.xListBox, New DragInitializeEventHandler(AddressOf OnDragInitialize2))
        End Sub

        'ListBox OnDragInitialize method implementation
        Private Sub OnDragInitialize2(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All
            Dim draggedShape As RadDiagramShape = TryCast(args.OriginalSource, RadDiagramShape)
            Dim shapes As List(Of RadDiagramShape) = New List(Of RadDiagramShape)()
            shapes.Add(draggedShape)
            Dim serializaedInfo = SerializationService.Default.SerializeItems(shapes)
            args.Data = serializaedInfo
        End Sub
        ' << raddiagram-features-raddiagrams-drag-drop-block_7-vb



        ' >> raddiagram-features-raddiagrams-drag-drop-block_11-vb
        Public Sub AddDragInitializingEventHandler()
            Call DragDropManager.AddDragInitializeHandler(Me.xListBox, New DragInitializeEventHandler(AddressOf OnDragInitialize3))
        End Sub

        'ListBox OnDragInitialize method implementation
        Private Sub OnDragInitialize3(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All
            args.Data = CType(args.OriginalSource, FrameworkElement).DataContext
            args.DragVisual = New ContentControl With {
                .Content = args.Data,
                .ContentTemplate = TryCast(Resources("ApplicationTemplate"), DataTemplate)
            }
        End Sub
        ' << raddiagram-features-raddiagrams-drag-drop-block_11-vb

        ' >> raddiagram-features-raddiagrams-drag-drop-block_13-vb
        Public Sub AddDropEventHandler()
            Call DragDropManager.AddDropHandler(Me.xDiagram, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDiagramDrop))
        End Sub

        Private Sub OnDiagramDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            e.Handled = True
            Dim shape As RadDiagramShape = New RadDiagramShape()
            Dim draggedData As ApplicationInfo = TryCast(TryCast(e.Data, DataObject).GetData(GetType(ApplicationInfo)), ApplicationInfo)
            shape.Content = If(draggedData IsNot Nothing, draggedData.Name, e.Data.ToString())
            Dim currentPosition = Me.xDiagram.GetTransformedPoint(e.GetPosition(Me.xDiagram))
            shape.Position = New Point(currentPosition.X, currentPosition.Y)

            Me.xDiagram.AddShape(shape)
        End Sub
        ' << raddiagram-features-raddiagrams-drag-drop-block_13-vb
    End Class
    ' >> raddiagram-features-raddiagrams-drag-drop-block_8-vb
    Public Class ApplicationInfo
        Public Property Price As Double

        Public Property IconPath As String

        Public Property Name As String

        Public Property Author As String
    End Class
    Public Class MainViewModel
        Private allApplicationsField As ObservableCollection(Of ApplicationInfo) = GenerateApplicationInfos()

        Public Property AllApplications As ObservableCollection(Of ApplicationInfo)
            Get
                Return allApplicationsField
            End Get
            Set(value As ObservableCollection(Of ApplicationInfo))
                allApplicationsField = value
            End Set
        End Property

        Public Shared Function GenerateApplicationInfos() As ObservableCollection(Of ApplicationInfo)
            Dim result As ObservableCollection(Of ApplicationInfo) = New ObservableCollection(Of ApplicationInfo)()

            Dim info1 As ApplicationInfo = New ApplicationInfo()
            info1.Name = "Large Collider"
            info1.Author = "C.E.R.N."
            info1.IconPath = "Images/Atom.png"
            result.Add(info1)

            Dim info2 As ApplicationInfo = New ApplicationInfo()
            info2.Name = "Paintbrush"
            info2.Author = "Imagine Inc."
            info2.IconPath = "Images/Brush.png"
            result.Add(info2)

            Dim info3 As ApplicationInfo = New ApplicationInfo()
            info3.Name = "Lively Calendar"
            info3.Author = "Control AG"
            info3.IconPath = "Images/CalendarEvents.png"
            result.Add(info3)

            Dim info4 As ApplicationInfo = New ApplicationInfo()
            info4.Name = "Fire Burning ROM"
            info4.Author = "The CD Factory"
            info4.IconPath = "Images/CDBurn.png"
            result.Add(info4)

            Dim info5 As ApplicationInfo = New ApplicationInfo()
            info5.Name = "Fav Explorer"
            info5.Author = "Star Factory"
            info5.IconPath = "Images/favorites.png"
            result.Add(info5)

            Return result
        End Function
    End Class
    ' << raddiagram-features-raddiagrams-drag-drop-block_8-vb
End Namespace
