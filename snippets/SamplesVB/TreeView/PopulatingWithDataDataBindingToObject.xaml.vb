Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataDataBindingToObject
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-populating-with-data-data-binding-to-object-block_2-vb
        Public Class Team
            Public Sub New(name As String)
                Me.Name = name
            End Sub
            Public Property Name As String
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-object-block_2-vb

        ' >> radtreeview-populating-with-data-data-binding-to-object-block_4-vb
        Public Class Division
            Public Sub New(name As String)
                Me.Name = name
                Teams = New ObservableCollection(Of Team)()
            End Sub
            Public Property Name As String
            Public Property Teams As ObservableCollection(Of Team)
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-object-block_4-vb

        ' >> radtreeview-populating-with-data-data-binding-to-object-block_6-vb
        Public Class League
            Public Sub New(name As String)
                Me.Name = name
                Divisions = New ObservableCollection(Of Division)()
            End Sub
            Public Property Name As String
            Public Property Divisions As ObservableCollection(Of Division)
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-object-block_6-vb

        ' >> radtreeview-populating-with-data-data-binding-to-object-block_8-vb
        Public Class RadTreeViewSampleData
            Public Sub New()
                InitializeLeaguesDataSource()
            End Sub
            Public Property LeaguesDataSource As ObservableCollection(Of League)
            Private Sub InitializeLeaguesDataSource()
                LeaguesDataSource = New ObservableCollection(Of League)()
                Dim l As League
                Dim d As Division
                LeaguesDataSource.Add(CSharpImpl.__Assign(l, New League("League A")))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division A"))))
                d.Teams.Add(New Team("Team I"))
                d.Teams.Add(New Team("Team II"))
                d.Teams.Add(New Team("Team III"))
                d.Teams.Add(New Team("Team IV"))
                d.Teams.Add(New Team("Team V"))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division B"))))
                d.Teams.Add(New Team("Team Blue"))
                d.Teams.Add(New Team("Team Red"))
                d.Teams.Add(New Team("Team Yellow"))
                d.Teams.Add(New Team("Team Green"))
                d.Teams.Add(New Team("Team Orange"))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division C"))))
                d.Teams.Add(New Team("Team East"))
                d.Teams.Add(New Team("Team West"))
                d.Teams.Add(New Team("Team North"))
                d.Teams.Add(New Team("Team South"))
                LeaguesDataSource.Add(CSharpImpl.__Assign(l, New League("League B")))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division A"))))
                d.Teams.Add(New Team("Team 1"))
                d.Teams.Add(New Team("Team 2"))
                d.Teams.Add(New Team("Team 3"))
                d.Teams.Add(New Team("Team 4"))
                d.Teams.Add(New Team("Team 5"))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division B"))))
                d.Teams.Add(New Team("Team Diamond"))
                d.Teams.Add(New Team("Team Heart"))
                d.Teams.Add(New Team("Team Club"))
                d.Teams.Add(New Team("Team Spade"))
                l.Divisions.Add((CSharpImpl.__Assign(d, New Division("Division C"))))
                d.Teams.Add(New Team("Team Alpha"))
                d.Teams.Add(New Team("Team Beta"))
                d.Teams.Add(New Team("Team Gamma"))
                d.Teams.Add(New Team("Team Delta"))
                d.Teams.Add(New Team("Team Epsilon"))
            End Sub

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
                Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                    target = value
                    Return value
                End Function
            End Class
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-object-block_8-vb

    End Class
End Namespace
