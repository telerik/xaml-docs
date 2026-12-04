Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Collections.ObjectModel
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Class DataItem
        Public Sub New()
        End Sub
        Public Sub New(text As String)
            Me.Text = text
        End Sub
        Public Property Text As String
    End Class

    Public Partial Class HowToUseCommandsWithTheRadcontextmenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_2-vb
        Public Class ExampleViewModel
            Implements INotifyPropertyChanged
            Private selectedItemField As DataItem
            Public Sub New()
                InitItems()
            End Sub
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
            Public Property Items As ObservableCollection(Of DataItem)
            Public Property SelectedItem As DataItem
                Get
                    Return selectedItemField
                End Get
                Set(value As DataItem)
                    If selectedItemField IsNot value Then
                        selectedItemField = value
                        OnNotifyPropertyChanged("SelectedItem")
                    End If
                End Set
            End Property
            Private Sub OnNotifyPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
            Private Sub InitItems()
                Dim items As ObservableCollection(Of DataItem) = New ObservableCollection(Of DataItem)()
                items.Add(New DataItem("Item 1"))
                items.Add(New DataItem("Item 2"))
                items.Add(New DataItem("Item 3"))
                Me.Items = items
            End Sub
        End Class
        ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_2-vb

        Public Class Default_Cs
            Inherits Window
            Private Sub InitializeComponent()
            End Sub

            ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_3-vb
            Private viewModel As ExampleViewModel
            Public Sub New()
                InitializeComponent()
                viewModel = New ExampleViewModel()
                DataContext = viewModel
            End Sub
            ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_3-vb
        End Class

        ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_6-vb
        Private Sub RadContextMenu_Opened(sender As Object, e As RoutedEventArgs)
            Dim item As ListBoxItem = Me.radContextMenu.GetClickedElement(Of ListBoxItem)()
            If item IsNot Nothing Then
                Me.listBox.SelectedItem = item.DataContext
            Else
                Me.listBox.SelectedItem = Nothing
            End If
        End Sub
        ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_6-vb

        Public NotInheritable Class ExampleViewModelHost
            Public Class ExampleViewModel

                ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_7-vb
                Private _MoveUpCommand As System.Windows.Input.RoutedUICommand, _MoveDownCommand As System.Windows.Input.RoutedUICommand
                Private Property Items As ObservableCollection(Of DataItem)
                Private selectedItemField As DataItem
                Private Property SelectedItem As DataItem
                    Get
                        Return selectedItemField
                    End Get
                    Set(value As DataItem)
                        selectedItemField = value
                    End Set
                End Property
                Private Sub InitItems()
                    Items = New ObservableCollection(Of DataItem)()
                End Sub

                Public Property MoveUpCommand As RoutedUICommand
                    Get
                        Return _MoveUpCommand
                    End Get
                    Private Set(value As RoutedUICommand)
                        _MoveUpCommand = value
                    End Set
                End Property

                Public Property MoveDownCommand As RoutedUICommand
                    Get
                        Return _MoveDownCommand
                    End Get
                    Private Set(value As RoutedUICommand)
                        _MoveDownCommand = value
                    End Set
                End Property
                ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_7-vb

                ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_8-vb
                Public Sub New()
                    MoveUpCommand = New RoutedUICommand("Move Up", "MoveUp", GetType(ExampleViewModel))
                    MoveDownCommand = New RoutedUICommand("Move Down", "MoveDown", GetType(ExampleViewModel))
                    InitItems()
                End Sub
                ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_8-vb

                ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_10-vb
                Public Sub MoveUp(sender As Object, e As ExecutedRoutedEventArgs)
                    If SelectedItem Is Nothing OrElse Items.IndexOf(TryCast(SelectedItem, DataItem)) = 0 Then
                        Return
                    End If
                    Dim item = SelectedItem
                    Dim index As Integer = Items.IndexOf(TryCast(item, DataItem))
                    Items.Remove(TryCast(item, DataItem))
                    Items.Insert(index - 1, TryCast(item, DataItem))
                    SelectedItem = item
                End Sub
                Public Sub MoveDown(sender As Object, e As ExecutedRoutedEventArgs)
                    If SelectedItem Is Nothing OrElse Items.IndexOf(TryCast(SelectedItem, DataItem)) = Items.Count - 1 Then
                        Return
                    End If
                    Dim item = SelectedItem
                    Dim index As Integer = Items.IndexOf(TryCast(item, DataItem))
                    Items.Remove(TryCast(item, DataItem))
                    Items.Insert(index + 1, TryCast(item, DataItem))
                    SelectedItem = item
                End Sub
                ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_10-vb

                ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_11-vb
                Public Function GetCommandBindings() As CommandBindingCollection
                    Dim bindings As CommandBindingCollection = New CommandBindingCollection()
                    bindings.Add(New CommandBinding(MoveUpCommand, AddressOf MoveUp))
                    bindings.Add(New CommandBinding(MoveDownCommand, AddressOf MoveDown))
                    Return bindings
                End Function
                ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_11-vb
            End Class

            Public Class Default_Cs
                Inherits Window
                Private Sub InitializeComponent()
                End Sub
                Private viewModel As ExampleViewModel

                ' >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_13-vb
                Public Sub New()
                    InitializeComponent()
                    viewModel = New ExampleViewModel()
                    DataContext = viewModel

                    Dim collection As CommandBindingCollection = viewModel.GetCommandBindings()
                    For Each commandBinding As CommandBinding In collection
                        CommandManager.RegisterClassCommandBinding(GetType(ListBoxItem), commandBinding)
                    Next
                End Sub
                ' << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_13-vb
            End Class
        End Class
    End Class
End Namespace
