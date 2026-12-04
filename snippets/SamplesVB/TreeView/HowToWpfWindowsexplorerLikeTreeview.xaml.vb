Imports System
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Telerik.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToWpfWindowsexplorerLikeTreeview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_3-vb
        Public Class File
            Public Sub New(fullPath As String, name As String)
                Me.FullPath = fullPath
                Me.Name = name
            End Sub
            Public Property FullPath As String
            Public Property Name As String
        End Class
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_3-vb

        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_5-vb
        Public Class Directory
            Private _Children As System.Collections.ObjectModel.ObservableCollection(Of Object)
            Public Sub New(fullPath As String, name As String)
                Me.FullPath = fullPath
                Me.Name = name
                Children = New ObservableCollection(Of Object)()
            End Sub
            Public Property FullPath As String
            Public Property Name As String
            Public Property IsReady As Boolean

            Public Property Children As ObservableCollection(Of Object)
                Get
                    Return _Children
                End Get
                Private Set(value As ObservableCollection(Of Object))
                    _Children = value
                End Set
            End Property
        End Class
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_5-vb

        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_7-vb
        Public Class Drive
            Private _Children As System.Collections.ObjectModel.ObservableCollection(Of Object)
            Public Sub New(name As String, isReady As Boolean)
                Me.Name = name
                Me.IsReady = isReady
                Children = New ObservableCollection(Of Object)()
            End Sub
            Public Property Name As String
            Public Property IsReady As Boolean

            Public Property Children As ObservableCollection(Of Object)
                Get
                    Return _Children
                End Get
                Private Set(value As ObservableCollection(Of Object))
                    _Children = value
                End Set
            End Property
        End Class
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_7-vb

        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_9-vb
        Public NotInheritable Class ServiceFacade
            Private _Drives As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.TreeView.HowToWpfWindowsexplorerLikeTreeview.Drive)
            Private Shared instanceField As ServiceFacade
            Public Shared ReadOnly Property Instance As ServiceFacade
                Get
                    If instanceField Is Nothing Then
                        instanceField = New ServiceFacade()
                        Call instanceField.Initialize()
                    End If
                    Return instanceField
                End Get
            End Property

            Public Property Drives As ObservableCollection(Of Drive)
                Get
                    Return _Drives
                End Get
                Private Set(value As ObservableCollection(Of Drive))
                    _Drives = value
                End Set
            End Property
            Private Sub Initialize()
            End Sub

            Friend Sub LoadChildren(drive As Directory)

            End Sub

            Friend Sub LoadChildren(drive As Drive)
                Throw New NotImplementedException()
            End Sub
        End Class
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_9-vb
        Friend Class Wrapper
            Private _Drives As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.TreeView.HowToWpfWindowsexplorerLikeTreeview.Drive)

            Public Property Drives As ObservableCollection(Of Drive)
                Get
                    Return _Drives
                End Get
                Private Set(value As ObservableCollection(Of Drive))
                    _Drives = value
                End Set
            End Property
            ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_11-vb
            Private Sub Initialize()
                Drives = New ObservableCollection(Of Drive)()
                Drives.Add(New Drive("My Computer", True))
                For Each drive In DriveInfo.GetDrives()
                    Drives(0).Children.Add(New Drive(drive.Name, drive.IsReady))
                Next
            End Sub
            ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_11-vb
        End Class




        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_18-vb
        Public Class MainViewModel
            Public Sub New()
                LoadOnDemandCommand = New DelegateCommand(AddressOf On_LoadOnDemandCommand)
                ItemPreparedCommand = New DelegateCommand(AddressOf On_ItemPreparedCommand)
            End Sub

            Public Property LoadOnDemandCommand As ICommand
            Public Property ItemPreparedCommand As ICommand

            Private Sub On_ItemPreparedCommand(obj As Object)
                Dim args = TryCast(obj, RadTreeViewItemPreparedEventArgs)
                If TypeOf args.PreparedItem.DataContext Is File Then
                    args.PreparedItem.IsLoadOnDemandEnabled = False
                End If
            End Sub

            Private Sub On_LoadOnDemandCommand(obj As Object)
                Dim args = TryCast(obj, RadRoutedEventArgs)
                Dim expandedItem As RadTreeViewItem = TryCast(args.OriginalSource, RadTreeViewItem)
                If expandedItem Is Nothing Then Return

                Dim drive As Drive = TryCast(expandedItem.Item, Drive)
                If drive IsNot Nothing Then
                    ServiceFacade.Instance.LoadChildren(drive)
                    If drive.Children.Count = 0 Then
                        drive.IsReady = False
                    End If
                    Return
                End If

                Dim directory As Directory = TryCast(expandedItem.Item, Directory)
                If directory IsNot Nothing Then
                    ServiceFacade.Instance.LoadChildren(directory)
                    If directory.Children.Count = 0 Then
                        directory.IsReady = False
                    End If
                End If
            End Sub
        End Class
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_18-vb

        ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_20-vb
        Public Sub LoadChildren(d As Drive)
            For Each directory In IO.Directory.GetDirectories(d.Name)
                Dim directoryInfo As DirectoryInfo = New DirectoryInfo(directory)
                d.Children.Add(New Directory(directory, directoryInfo.Name))
            Next
            For Each file In IO.Directory.GetFiles(d.Name)
                Dim fileInfo As FileInfo = New FileInfo(file)
                d.Children.Add(New File(file, fileInfo.Name))
            Next
        End Sub

        Public Sub LoadChildren(d As Directory)
            For Each directory In IO.Directory.GetDirectories(d.FullPath)
                Dim directoryInfo As DirectoryInfo = New DirectoryInfo(directory)
                d.Children.Add(New Directory(directory, directoryInfo.Name))
            Next
            For Each file In IO.Directory.GetFiles(d.FullPath)
                Dim fileInfo As FileInfo = New FileInfo(file)
                d.Children.Add(New File(file, fileInfo.Name))
            Next
        End Sub
        ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_20-vb

    End Class
    ' >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_15-vb
    Public Class ItemStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is Drive Then
                Return DriveStyle
            ElseIf TypeOf item Is IO.Directory Then
                Return DirectoryStyle
            ElseIf TypeOf item Is IO.File Then
                Return FileStyle
            End If
            Return MyBase.SelectStyle(item, container)
        End Function

        Public Property DirectoryStyle As Style
        Public Property FileStyle As Style
        Public Property DriveStyle As Style
    End Class
    ' << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_15-vb



End Namespace
