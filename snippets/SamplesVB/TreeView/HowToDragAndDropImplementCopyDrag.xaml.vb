Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView
Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeView
    Public Class Team
        Public Sub New(name As String)
            Me.Name = name
        End Sub
        Public Property Name As String
    End Class

    Public Class Division
        Public Sub New(name As String)
            Me.Name = name
            Teams = New List(Of Team)()
        End Sub
        Public Property Name As String
        Public Property Teams As List(Of Team)
    End Class

    Public Class League
        Public Sub New(name As String)
            Me.Name = name
            Divisions = New List(Of Division)()
        End Sub
        Public Property Name As String
        Public Property Divisions As List(Of Division)
    End Class

    Public Partial Class HowToDragAndDropImplementCopyDrag
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpDragOverHandler1()
            ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_3-vb
            Call DragDropManager.AddDragOverHandler(Me.radTreeView2, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver), True)
            ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_3-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_5-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing Then
                options.DropAction = DropAction.Copy
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_5-vb

        Private Sub WireUpDragOverHandler2()
            ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_7-vb
            Call DragDropManager.AddDragOverHandler(Me.xTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver), True)
            ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_7-vb
        End Sub

        Private Sub WireUpDropHandlers()
            ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_10-vb
            Call DragDropManager.AddDropHandler(Me.xTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop), True)
            Call DragDropManager.AddDragDropCompletedHandler(Me.xTreeView, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted), True)
            ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_10-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_12-vb
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing Then
                options.DropAction = DropAction.None
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_12-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_14-vb
        Private Function CopyTeam(team As Team) As Team
            Return New Team(team.Name)
        End Function

        Private Function CopyDivision(division As Division) As Division
            Dim lCopyDivision As Division = New Division(division.Name)
            For Each team In division.Teams
                lCopyDivision.Teams.Add(CopyTeam(team))
            Next
            Return lCopyDivision
        End Function

        Private Function CopyLeague(league As League) As League
            Dim lCopyLeague As League = New League(league.Name)
            For Each division In league.Divisions
                lCopyLeague.Divisions.Add(CopyDivision(division))
            Next
            Return lCopyLeague
        End Function
        ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_14-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_16-vb
        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing Then
                Dim item = options.DraggedItems.FirstOrDefault()
                If options.DropTargetItem IsNot Nothing Then
                    If TypeOf item Is Team Then
                        If options.DropPosition = DropPosition.Inside AndAlso TypeOf options.DropTargetItem.Item Is Division Then
                            TryCast(options.DropTargetItem.Item, Division).Teams.Add(CopyTeam(CType(item, Team)))
                        ElseIf options.DropPosition <> DropPosition.Inside AndAlso TypeOf options.DropTargetItem.Item Is Team Then
                            Dim parentDivision As Division = TryCast(options.DropTargetItem.ParentItem.Item, Division)
                            Select Case options.DropPosition
                                Case DropPosition.After
                                    parentDivision.Teams.Insert(options.DropTargetItem.Index + 1, CopyTeam(CType(item, Team)))
                                Case DropPosition.Before
                                    parentDivision.Teams.Insert(options.DropTargetItem.Index, CopyTeam(CType(item, Team)))
                            End Select
                        End If
                    ElseIf TypeOf item Is Division Then
                        If options.DropPosition = DropPosition.Inside AndAlso TypeOf options.DropTargetItem.Item Is League Then
                            TryCast(options.DropTargetItem.Item, League).Divisions.Add(CopyDivision(CType(item, Division)))
                        ElseIf options.DropPosition <> DropPosition.Inside AndAlso TypeOf options.DropTargetItem.Item Is Division Then
                            Dim parentLeague As League = TryCast(options.DropTargetItem.ParentItem.Item, League)
                            Select Case options.DropPosition
                                Case DropPosition.After
                                    parentLeague.Divisions.Insert(options.DropTargetItem.Index + 1, CopyDivision(CType(item, Division)))
                                Case DropPosition.Before
                                    parentLeague.Divisions.Insert(options.DropTargetItem.Index, CopyDivision(CType(item, Division)))
                            End Select
                        End If
                    ElseIf TypeOf item Is League Then
                        If options.DropTargetItem Is Nothing AndAlso options.DropTargetTree IsNot Nothing Then
                            TryCast(options.DropTargetTree.ItemsSource, IList).Add(CopyLeague(CType(item, League)))
                        ElseIf options.DropPosition <> DropPosition.Inside AndAlso TypeOf options.DropTargetItem.Item Is League Then
                            Dim source As IList = TryCast(options.DropTargetItem.ParentTreeView.ItemsSource, IList)
                            Select Case options.DropPosition
                                Case DropPosition.After
                                    source.Insert(options.DropTargetItem.Index + 1, CopyLeague(CType(item, League)))
                                Case DropPosition.Before
                                    source.Insert(options.DropTargetItem.Index, CopyLeague(CType(item, League)))
                            End Select
                        End If
                    End If

                End If
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_16-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_18-vb
        Private Sub OnDrop2(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing Then
                options.DropAction = DropAction.None
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_18-vb

    End Class
    Friend Class RadTreeViewSecondSampleData


    End Class
End Namespace
