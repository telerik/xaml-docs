Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Persistence
Imports System.IO

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class PersistenceFrameworkDataBindingTips
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private myControl As RadButton
        Private mySavedStream As Stream
        ' >> radpersistenceframework-persistence-framework-data-binding-tips-block_1-vb
        Private Sub MyUserControl_Loaded(sender As Object, e As RoutedEventArgs)
            Dim manager As PersistenceManager = New PersistenceManager()
            manager.Load(myControl, mySavedStream)
        End Sub

        ' << radpersistenceframework-persistence-framework-data-binding-tips-block_1-vb

    End Class
End Namespace
