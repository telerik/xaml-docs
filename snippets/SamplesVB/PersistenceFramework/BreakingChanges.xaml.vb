Imports Telerik.Windows.Controls
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.Storage

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class BreakingChanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-breaking-changes-block_1-vb
            ' add Telerik types
            Dim manager As PersistenceManager = New PersistenceManager().AllowNavigationControls().AllowRichTextBoxControls()

            ' add custom types
            manager.AllowedTypes.Add(GetType(MyCustomType))

            Dim isoProvider As IsolatedStorageProvider = New IsolatedStorageProvider(manager)
            ' << radpersistenceframework-breaking-changes-block_1-vb
        End Sub

        Friend Class MyCustomType

        End Class

    End Class
End Namespace
