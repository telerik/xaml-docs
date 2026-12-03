Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToHowtoCutomizeRadtreelistview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-howto-cutomize-radtreelistview-block_2-vb
        Public Class League
            Public Property Name As String
            Public Sub New()
                Items = New ObservableCollection(Of Team)()
            End Sub
            Public Property Items As ObservableCollection(Of Team)
        End Class

        Public Class Team
            Public Property Name As String
            Public Sub New()
                Items = New ObservableCollection(Of Player)()
            End Sub
            Public Property Items As ObservableCollection(Of Player)
        End Class

        Public Class Player
            Public Property Name As String
        End Class
        ' << radtreeview-how-to-howto-cutomize-radtreelistview-block_2-vb

        ' >> radtreeview-how-to-howto-cutomize-radtreelistview-block_3-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Property Data As ObservableCollection(Of League)
            Public Sub SetDataContext()
                Data = GetData()
                DataContext = Me
            End Sub

            Private Function GetData() As ObservableCollection(Of League)
                Dim result = New ObservableCollection(Of League)()
                For i = 0 To 1
                    Dim league As League = New League() With {
                        .Name = "League " & i.ToString()
                    }
                    For j = 0 To 3
                        Dim team As Team = New Team() With {
                            .Name = "Team " & j.ToString()
                        }
                        league.Items.Add(team)
                        For p = 0 To 9
                            Dim player As Player = New Player() With {
                                .Name = "Player " & p.ToString()
                            }
                            team.Items.Add(player)
                        Next
                    Next
                    result.Add(league)
                Next
                Return result
            End Function
        End Class
        ' << radtreeview-how-to-howto-cutomize-radtreelistview-block_3-vb

    End Class
End Namespace
