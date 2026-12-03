Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class PopulatingWithTabsPopulatingDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtabcontrol-populating-with-tabs-populating-data-binding-block_3-vb
            Dim radTabControl As RadTabControl = New RadTabControl()
            radTabControl.DataContext = New Collection(Of WordDocument)()
            ' << radtabcontrol-populating-with-tabs-populating-data-binding-block_3-vb

            ' >> radtabcontrol-populating-with-tabs-populating-data-binding-block_6-vb
            Dim radTabControl2 As RadTabControl = New RadTabControl()
            radTabControl2.ItemsSource = New Collection(Of Person)()
            radTabControl2.DisplayMemberPath = "Name"
            ' << radtabcontrol-populating-with-tabs-populating-data-binding-block_6-vb
        End Sub

        Private Class WordDocument
        End Class
    End Class
End Namespace
