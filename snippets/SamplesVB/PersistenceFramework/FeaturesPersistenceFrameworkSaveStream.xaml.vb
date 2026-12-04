Imports System.Windows
Imports Telerik.Windows.Persistence
Imports System.IO

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class FeaturesPersistenceFrameworkSaveStream
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpersistenceframework-features-persistence-framework-save-stream-block_2-vb
        Private stream As Stream
        Private Sub Save(sender As Object, e As RoutedEventArgs)
            Dim manager As PersistenceManager = New PersistenceManager()
            stream = manager.Save(Me.treeView)
        End Sub
        ' << radpersistenceframework-features-persistence-framework-save-stream-block_2-vb

        ' >> radpersistenceframework-features-persistence-framework-save-stream-block_3-vb
        Private Sub Load(sender As Object, e As RoutedEventArgs)
            Dim manager As PersistenceManager = New PersistenceManager()
            stream.Position = 0L
            manager.Load(Me.treeView, stream)
        End Sub
        ' << radpersistenceframework-features-persistence-framework-save-stream-block_3-vb

    End Class
End Namespace
