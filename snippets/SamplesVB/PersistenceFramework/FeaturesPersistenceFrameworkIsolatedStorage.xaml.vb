Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.Storage

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class FeaturesPersistenceFrameworkIsolatedStorage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpersistenceframework-features-persistence-framework-isolated-storage-block_2-vb
        Private Sub Save(sender As Object, e As RoutedEventArgs)
            Dim manager = New PersistenceManager().AllowNavigationControls().AllowRichTextBoxControls()
            manager.AllowedTypes.Add(GetType(MyCustomType))

            Dim isoProvider As IsolatedStorageProvider = New IsolatedStorageProvider(manager)
            isoProvider.SaveToStorage()
        End Sub

        Private Sub Load(sender As Object, e As RoutedEventArgs)
            Dim manager = New PersistenceManager().AllowNavigationControls().AllowRichTextBoxControls()
            manager.AllowedTypes.Add(GetType(MyCustomType))

            Dim isoProvider As IsolatedStorageProvider = New IsolatedStorageProvider(manager)
            isoProvider.LoadFromStorage()
        End Sub
        ' << radpersistenceframework-features-persistence-framework-isolated-storage-block_2-vb
        Friend Class MyCustomType

        End Class
    End Class

End Namespace
