Imports System.Windows
Imports Telerik.Windows.Persistence.Storage
Imports System.IO
Imports Telerik.Windows.Persistence

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class PersistenceFrameworkGettingStarted
        Inherits Window
        Private persistenceManager As PersistenceManager
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-persistence-framework-getting-started-block_2-vb
            Dim isoProvider As IsolatedStorageProvider = New IsolatedStorageProvider(persistenceManager)
            isoProvider.SaveToStorage()
            ' << radpersistenceframework-persistence-framework-getting-started-block_2-vb
        End Sub



        ' >> radpersistenceframework-persistence-framework-getting-started-block_4-vb
        Private stream As Stream
        Private Sub Save(sender As Object, e As RoutedEventArgs)
            Dim manager As PersistenceManager = New PersistenceManager()
            stream = manager.Save(Me.treeView)
        End Sub
        ' << radpersistenceframework-persistence-framework-getting-started-block_4-vb

        ' >> radpersistenceframework-persistence-framework-getting-started-block_5-vb
        Private Sub Load(sender As Object, e As RoutedEventArgs)
            stream.Position = 0L
            Dim manager As PersistenceManager = New PersistenceManager()
            manager.Load(Me.treeView, stream)
        End Sub
        ' << radpersistenceframework-persistence-framework-getting-started-block_5-vb

    End Class
End Namespace
