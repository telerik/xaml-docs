Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Controls
Imports Telerik.Windows.DragDrop
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToDragDropGridviewDiagram
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-drag-drop-gridview-diagram-example_1_creating_viewmodels-vb
        Public Class Employee
            Public Sub New(firstName As String, lastName As String)
                Me.FirstName = firstName
                Me.LastName = lastName
            End Sub
            Public Property FirstName As String
            Public Property LastName As String
            Public ReadOnly Property Name As String
                Get
                    Return FirstName & " " & LastName
                End Get
            End Property
        End Class
        Public Class EmployeeGraphSource
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, LinkViewModelBase(Of NodeViewModelBase))
        End Class
        Public Class MainViewModel
            Public Property EmployeeGraphSource As EmployeeGraphSource
            Public Property EmployeeData As ObservableCollection(Of Employee)

            Public Sub New()
                EmployeeData = GetEmployee()
                EmployeeGraphSource = New EmployeeGraphSource()
            End Sub

            Private Function GetEmployee() As ObservableCollection(Of Employee)
                Dim data = New ObservableCollection(Of Employee)()
                data.Add(New Employee("Nancy", "Davolio"))
                data.Add(New Employee("Andrew", "Fuller"))
                data.Add(New Employee("Janet", "Leverling"))
                data.Add(New Employee("Margaret", "Peacock"))
                data.Add(New Employee("Steven", "Buchanan"))
                data.Add(New Employee("Michael", "Suyama"))
                data.Add(New Employee("Robert", "King"))
                data.Add(New Employee("Laura", "Callahan"))
                data.Add(New Employee("Anne", "Dodsworth"))
                Return data
            End Function
        End Class
        ' << radgridview-how-to-drag-drop-gridview-diagram-example_1_creating_viewmodels-vb

        Public Class MainWindow
            ' >> radgridview-how-to-drag-drop-gridview-diagram-example_3_setting_datacontext-vb
            Public Sub New()
                InitializeComponent()
                DataContext = New MainViewModel()
            End Sub
            ' << radgridview-how-to-drag-drop-gridview-diagram-example_3_setting_datacontext-vb

            Public Sub InitializeComponent()
            End Sub

            Public Property DataContext As Object
        End Class



        ' >> radgridview-how-to-drag-drop-gridview-diagram-example_8_previewdrop_event_handler-vb
        Private Sub RadDiagram_PreviewDrop(sender As Object, e As System.Windows.DragEventArgs)
            Dim droppedRow = e.Data.GetData(GetType(GridViewRow))
            Dim employee = TryCast(TryCast(droppedRow, GridViewRow).DataContext, Employee)

            Dim node As NodeViewModelBase = New NodeViewModelBase()
            node.Position = e.GetPosition(Me.xDiagram)
            node.Content = employee.FirstName & " " & employee.LastName

            TryCast(DataContext, MainViewModel).EmployeeGraphSource.AddNode(node)
            TryCast(DataContext, MainViewModel).EmployeeData.Remove(employee)
        End Sub
        ' << radgridview-how-to-drag-drop-gridview-diagram-example_8_previewdrop_event_handler-vb
    End Class

    ' >> radgridview-how-to-drag-drop-gridview-diagram-example_5_creating_custom_attached_property-vb
    Public Class DragDropBehavior
        Public Shared ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(DragDropBehavior), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnIsEnabledPropertyChanged)))

        Public Shared Function GetIsEnabled(obj As DependencyObject) As Boolean
            Return obj.GetValue(IsEnabledProperty)
        End Function

        Public Shared Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
            obj.SetValue(IsEnabledProperty, value)
        End Sub

        Private Shared Sub OnIsEnabledPropertyChanged(dependencyObject As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim gridView = TryCast(dependencyObject, RadGridView)
            If gridView IsNot Nothing Then
                Call DragDropManager.AddDragInitializeHandler(gridView, New DragInitializeEventHandler(AddressOf OnGridViewRowDragInitialize))
            End If
        End Sub

        Private Shared Sub OnGridViewRowDragInitialize(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All
            args.DragVisualOffset = New Point(args.RelativeStartPoint.X, args.RelativeStartPoint.Y)
            Dim employee = TryCast(TryCast(args.OriginalSource, FrameworkElement).DataContext, Employee)
            args.DragVisual = New TextBlock() With {
                .Margin = New Thickness(5),
                .Background = Brushes.Bisque,
                .Text = employee.Name
            }
        End Sub

        Public Class Employee
            Private _Name As String

            Public Property Name As String
                Get
                    Return _Name
                End Get
                Friend Set(value As String)
                    _Name = value
                End Set
            End Property
        End Class
    End Class
    ' << radgridview-how-to-drag-drop-gridview-diagram-example_5_creating_custom_attached_property-vb
End Namespace
