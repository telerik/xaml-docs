Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesCommandSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-command-support-block_2-vb
        Public Class ItemModel
            Inherits ViewModelBase
            Private inInEditMode As Boolean
            Public Property IsInEditMode As Boolean
                Get
                    Return inInEditMode
                End Get
                Set(value As Boolean)
                    If inInEditMode <> value Then
                        inInEditMode = value
                        OnPropertyChanged("IsInEditMode")
                    End If
                End Set
            End Property

            Private headerField As String
            Public Property Header As String
                Get
                    Return headerField
                End Get
                Set(value As String)
                    If Not Equals(headerField, value) Then
                        headerField = value
                        OnPropertyChanged("Header")
                    End If
                End Set
            End Property

            Public Property EditCommand As DelegateCommand

            Public Property Children As ObservableCollection(Of ItemModel)
        End Class
        ' << radtreeview-features-command-support-block_2-vb

        ' >> radtreeview-features-command-support-block_4-vb
        Public Class ViewModel
            Public Sub New()
                Items = New ObservableCollection(Of ItemModel)()
                GenerateItems()
            End Sub

            Public Property Items As ObservableCollection(Of ItemModel)

            Private Sub GenerateItems()
                Dim children As ObservableCollection(Of ItemModel)
                For j As Byte = 1 To 4
                    children = New ObservableCollection(Of ItemModel)()
                    For i As Byte = 1 To 3
                        children.Add(New ItemModel() With {
    .Header = String.Format("Child {0} of root {1}", i, j),
    .EditCommand = New DelegateCommand(Sub(x) OnEditCommandExecute(x))
})
                    Next
                    Items.Add(New ItemModel() With {
    .Header = String.Format("Root Item {0}", j),
    .Children = children,
    .EditCommand = New DelegateCommand(Sub(x) OnEditCommandExecute(x))
})
                Next
            End Sub

            Private Sub OnEditCommandExecute(sender As Object)
                Dim item = TryCast(sender, ItemModel)
                If item IsNot Nothing Then
                    item.IsInEditMode = True
                End If
            End Sub
        End Class
        ' << radtreeview-features-command-support-block_4-vb

    End Class
End Namespace
