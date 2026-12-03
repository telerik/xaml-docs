Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.TabbedWindow
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabbedWindow
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Block1Container
            Private TotalTabCount As Integer = 0
            Private MaxTabCount As Integer = 10
            Private Items As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()

            ' >> radtabbedwindow-events-block_2-vb
            Private Sub RadTabbedWindow_AddingNewTab(sender As Object, e As TabControlAddingNewTabEventArgs)
                If TotalTabCount > MaxTabCount Then ' replace with your cancel condition
                    e.Cancel = True
                Else
                    e.Item = New Person("P " & Items.Count.ToString())
                End If
            End Sub
            ' << radtabbedwindow-events-block_2-vb
        End Class

        Private Class Block3Container
            ' >> radtabbedwindow-events-block_4-vb
            Private Sub RadTabbedWindow_AddingNewTab(sender As Object, e As TabControlAddingNewTabEventArgs)
                Dim tabItem As RadTabItem = TryCast(e.Item, RadTabItem)
                If tabItem IsNot Nothing Then
                    tabItem.Header = "New tab"
                    tabItem.Content = "Empty tab"
                End If
            End Sub
            ' << radtabbedwindow-events-block_4-vb
        End Class

        Private Class Block5Container
            Private Sub MainWindow_AddingNewTab(sender As Object, e As AddingNewTabEventArgs)
            End Sub

            ' >> radtabbedwindow-events-block_6-vb
            Private Sub MainWindow_TabbedWindowCreating(sender As Object, e As TabbedWindowCreatingEventArgs)
                Dim tab = TryCast(e.DraggedItem, RadTabItem)
                If tab IsNot Nothing AndAlso Equals(tab.Header.ToString(), "Progress") Then ' replace with your cancel condition
                    e.Cancel = True
                Else
                    AddHandler e.NewWindow.AddingNewTab, AddressOf MainWindow_AddingNewTab ' the AddingNewTab handler of the main RadTabbedWindow
                End If
            End Sub
            ' << radtabbedwindow-events-block_6-vb
        End Class

        Private Class Block7Container
            ' >> radtabbedwindow-events-block_8-vb
            Private Sub MainWindow_TabbedWindowCreating(sender As Object, e As TabbedWindowCreatingEventArgs)
                Dim tabItem = TryCast(e.DraggedItem, MyTabItem)
                If tabItem IsNot Nothing AndAlso Equals(tabItem.Header, "Progress") Then
                    e.NewWindow.ItemsSource = Nothing
                ElseIf tabItem IsNot Nothing AndAlso Equals(tabItem.Header, "Microsoft") Then
                    Dim collection = TryCast(e.NewWindow.ItemsSource, ObservableCollection(Of Object))
                    If collection IsNot Nothing Then
                        collection.Add(New MyTabItem() With {
                            .Header = "My tab 1"
                        })
                        collection.Add(New MyTabItem() With {
                            .Header = "My tab 2"
                        })
                    End If
                Else
                    Dim collection = New ObservableCollection(Of Person)()
                    collection.Add(New Person() With {
                        .Name = "John Doe",
                        .Age = 23
                    })
                    e.NewWindow.ItemsSource = collection
                    e.NewWindow.DisplayMemberPath = "Name"
                End If
            End Sub
            ' << radtabbedwindow-events-block_8-vb
        End Class

    End Class

    Public Class TabControlAddingNewTabEventArgs
        Inherits EventArgs
        Public Property Cancel As Boolean
        Public Property Item As Object
    End Class

    Public Class Person
        Public Sub New()
        End Sub

        Public Sub New(name As String)
            Me.Name = name
        End Sub

        Public Property Name As String
        Public Property Age As Integer
    End Class

    Public Class MyTabItem
        Public Property Header As String
    End Class
End Namespace
