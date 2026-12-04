Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Input
Imports System

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToAddContextMenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-add-context-menu-block_2-vb
        Public Enum ActionToTake
            CreateSibling
            Delete
        End Enum

        Public Class UpdateNeededEventArgs
            Inherits EventArgs
            Public Property ActionToTake As ActionToTake
        End Class

        Public MustInherit Class BaseModel
            Inherits ViewModelBase


            Private _DeleteCommand As System.Windows.Input.ICommand, _NewSiblingCommand As System.Windows.Input.ICommand, _NewChildCommand As System.Windows.Input.ICommand
            Public Sub New()
                DeleteCommand = New DelegateCommand(AddressOf OnDeleteCommandExecuted)
                NewSiblingCommand = New DelegateCommand(AddressOf OnNewSiblingCommandExecuted)
                NewChildCommand = New DelegateCommand(AddressOf OnNewChildExecuted)
            End Sub

            Public Property DeleteCommand As ICommand
                Get
                    Return _DeleteCommand
                End Get
                Private Set(value As ICommand)
                    _DeleteCommand = value
                End Set
            End Property

            Public Property NewSiblingCommand As ICommand
                Get
                    Return _NewSiblingCommand
                End Get
                Private Set(value As ICommand)
                    _NewSiblingCommand = value
                End Set
            End Property

            Public Property NewChildCommand As ICommand
                Get
                    Return _NewChildCommand
                End Get
                Private Set(value As ICommand)
                    _NewChildCommand = value
                End Set
            End Property

            Public Event UpdateNeeded As EventHandler(Of UpdateNeededEventArgs)

            Protected MustOverride Sub OnNewChildExecuted(obj As Object)

            Protected Overridable Sub OnUpdateNeeded(e As UpdateNeededEventArgs)
                Dim handler = UpdateNeededEvent
                handler?.Invoke(Me, e)
            End Sub

            Private Sub OnDeleteCommandExecuted(obj As Object)
                OnUpdateNeeded(New UpdateNeededEventArgs() With {
                    .ActionToTake = ActionToTake.Delete
                })
            End Sub

            Private Sub OnNewSiblingCommandExecuted(obj As Object)
                OnUpdateNeeded(New UpdateNeededEventArgs() With {
                    .ActionToTake = ActionToTake.CreateSibling
                })
            End Sub
        End Class

        Public Class Division
            Inherits BaseModel
            Public Sub New(name As String)
                Me.Name = name
            End Sub
            Private nameField As String
            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(nameField, value) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Protected Overrides Sub OnNewChildExecuted(obj As Object)
                ' Add children here
            End Sub
        End Class

        Public Class League
            Inherits BaseModel
            Private divisionsField As ObservableCollection(Of Division) = New ObservableCollection(Of Division)()

            Public Sub New(name As String, divisions As ObservableCollection(Of Division))
                Me.Name = name
                Me.Divisions = divisions

                For Each division In Me.Divisions
                    AddHandler division.UpdateNeeded, AddressOf Division_UpdateNeeded
                Next
            End Sub

            Public Property Name As String
            Public Property Divisions As ObservableCollection(Of Division)
                Get
                    Return divisionsField
                End Get

                Set(value As ObservableCollection(Of Division))
                    If divisionsField IsNot value Then
                        divisionsField = value
                        OnPropertyChanged("Divisions")
                    End If
                End Set
            End Property

            Protected Overrides Sub OnNewChildExecuted(obj As Object)
                Divisions.Add(New Division("New Division"))
            End Sub

            Private Sub Division_UpdateNeeded(sender As Object, e As UpdateNeededEventArgs)
                Select Case e.ActionToTake
                    Case ActionToTake.CreateSibling
                        Divisions.Add(New Division("New Division"))
                    Case ActionToTake.Delete
                        Dim divisionToDelete = TryCast(sender, Division)
                        Divisions.Remove(divisionToDelete)
                    Case Else
                End Select
            End Sub
        End Class

        Public Class ViewModel
            Inherits ViewModelBase
            Private leaguesField As ObservableCollection(Of League) = New ObservableCollection(Of League)()

            Public Sub New(leagues As ObservableCollection(Of League))
                Me.Leagues = leagues
                For Each league In leagues
                    AddHandler league.UpdateNeeded, AddressOf League_UpdateNeeded
                Next
            End Sub

            Public Property DeleteCommand As ICommand

            Public Property Leagues As ObservableCollection(Of League)
                Get
                    Return leaguesField
                End Get

                Set(value As ObservableCollection(Of League))
                    If leaguesField IsNot value Then
                        leaguesField = value
                        OnPropertyChanged("Leagues")
                    End If
                End Set

            End Property

            Private Sub League_UpdateNeeded(sender As Object, e As UpdateNeededEventArgs)
                Select Case e.ActionToTake
                    Case ActionToTake.CreateSibling
                        Leagues.Add(New League("New League", New ObservableCollection(Of Division)()))
                    Case ActionToTake.Delete
                        Dim leagueToRemove = TryCast(sender, League)
                        Leagues.Remove(leagueToRemove)
                    Case Else
                End Select
            End Sub
        End Class
        ' << radtreeview-how-to-add-context-menu-block_2-vb

        ' >> radtreeview-how-to-add-context-menu-block_5-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub SetDataContext()
                DataContext = SetUpViewModel()
            End Sub
            Private Function SetUpViewModel() As ViewModel
                Dim leagues = New ObservableCollection(Of League)()
                For i = 1 To 5
                    Dim divisions = New ObservableCollection(Of Division)()
                    For j = 1 To 5
                        Dim division = New Division("Division " & j.ToString())
                        divisions.Add(division)
                    Next

                    Dim league = New League("League " & i.ToString(), divisions)
                    leagues.Add(league)
                Next

                Return New ViewModel(leagues)
            End Function
        End Class
        ' << radtreeview-how-to-add-context-menu-block_5-vb

    End Class
End Namespace
