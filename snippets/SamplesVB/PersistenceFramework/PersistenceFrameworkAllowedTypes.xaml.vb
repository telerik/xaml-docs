Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.Events
Imports Telerik.Windows.Persistence.Storage

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class PersistenceFrameworkAllowedTypes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-persistence-framework-allowed-types-block_1-vb
            Dim manager As PersistenceManager = New PersistenceManager()
            manager.AllowedTypes.Add(GetType(SolidColorBrush))
            ' << radpersistenceframework-persistence-framework-allowed-types-block_1-vb



            ' >> radpersistenceframework-persistence-framework-allowed-types-block_3-vb
            Dim persistenceManager As PersistenceManager = New PersistenceManager().AllowDockingControls().AllowNavigationControls()
            ' << radpersistenceframework-persistence-framework-allowed-types-block_3-vb




        End Sub
        Friend Class wrapperClass
            Private Sub SetData()
                Dim manager As PersistenceManager = New PersistenceManager()
                ' >> radpersistenceframework-persistence-framework-allowed-types-block_4-vb
                Dim listBox = New Controls.ListBox()
                manager.AllowedTypes.Add(listBox.SelectedItems(0).GetType())
                ' << radpersistenceframework-persistence-framework-allowed-types-block_4-vb
            End Sub
        End Class

        Friend Class Wrapper
            Private Sub SetData()
                ' >> radpersistenceframework-persistence-framework-allowed-types-block_2-vb
                Dim manager As PersistenceManager = New PersistenceManager()
                manager.AllowedTypes.Add(GetType(SolidColorBrush))
                ' << radpersistenceframework-persistence-framework-allowed-types-block_2-vb
            End Sub
        End Class


        ' >> radpersistenceframework-persistence-framework-allowed-types-block_5-vb
        Private Sub Manager_TypeRestored(sender As Object, e As TypeRestoredEventArgs)
            Dim type = e.Type ' Review the type and decide whether to allow the PersistenceFramework to instantiate it by adding it to the AllowedTypes collection.
        End Sub
        ' << radpersistenceframework-persistence-framework-allowed-types-block_5-vb

        Friend Class MyCustomType
            Private Sub TestType()
                ' >> radpersistenceframework-persistence-framework-allowed-types-block_6-vb
                Dim manager As PersistenceManager = New PersistenceManager().AllowDockingControls().AllowNavigationControls()

                manager.AllowedTypes.Add(GetType(MyCustomType))

                Dim isoProvider As IsolatedStorageProvider = New IsolatedStorageProvider(manager)
                ' << radpersistenceframework-persistence-framework-allowed-types-block_6-vb
            End Sub

        End Class
    End Class
End Namespace
