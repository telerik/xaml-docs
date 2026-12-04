Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Data.CollectionNavigator

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesCollectioneditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-collectioneditor-block_7-vb
            Me.CollectionEditor.CommandProvider = New CustomCommandProvider(Me.CollectionEditor)
            ' << radpropertygrid-features-collectioneditor-block_7-vb
        End Sub
        Public Class CustomCommandProvider3
            ' >> radpropertygrid-features-collectioneditor-block_2-vb
            Private Sub MoveCurrentToNext()
            End Sub
            Private Sub MoveCurrentToPrevious()
            End Sub
            Private Sub Delete()
            End Sub
            Private Sub AddNew()
            End Sub
            ' << radpropertygrid-features-collectioneditor-block_2-vb

            ' >> radpropertygrid-features-collectioneditor-block_3-vb
            Private Function CanMoveCurrentToNextExecute() As Boolean
                Return True
            End Function
            Private Function CanMoveCurrentToPreviousExecute() As Boolean
                Return True
            End Function
            Private Function CanDeleteExecute() As Boolean
                Return True
            End Function
            Private Function CanAddNewExecute() As Boolean
                Return True
            End Function
            ' << radpropertygrid-features-collectioneditor-block_3-vb
        End Class
        ' >> radpropertygrid-features-collectioneditor-block_4-vb
        Public Class CustomCommandProvider
            Inherits CollectionNavigatorBaseCommandProvider
            Public Sub New()
                MyBase.New(Nothing)
            End Sub
            Public Sub New(collectionEditor As CollectionNavigatorBase)
                MyBase.New(collectionEditor)
                CollectionNavigator = collectionEditor
            End Sub
        End Class
        ' << radpropertygrid-features-collectioneditor-block_4-vb

        Public Class CustomCommandProvider2
            Inherits CollectionNavigatorBaseCommandProvider
            Public Sub New()
                MyBase.New(Nothing)
            End Sub
            ' >> radpropertygrid-features-collectioneditor-block_5-vb
            Public Overrides Sub MoveCurrentToNext()
                Dim result = MessageBox.Show("MoveCurrentToNext ?", "MoveCurrentToNext", MessageBoxButton.OKCancel)
                If result = MessageBoxResult.OK Then
                    CollectionNavigator.MoveCurrentToNext()
                End If
            End Sub
            Public Overrides Sub MoveCurrentToPrevious()
                Dim result = MessageBox.Show("MoveCurrentToPrevious ?", "MoveCurrentToPrevious", MessageBoxButton.OKCancel)
                If result = MessageBoxResult.OK Then
                    CollectionNavigator.MoveCurrentToPrevious()
                End If
            End Sub
            ' << radpropertygrid-features-collectioneditor-block_5-vb
        End Class


    End Class
End Namespace
