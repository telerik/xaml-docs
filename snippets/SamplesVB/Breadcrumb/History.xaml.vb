Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Breadcrumb

Namespace WpfApplication.SamplesCS.Breadcrumb
    Public Partial Class History
        Inherits Window
        Private radBreadCrumb As RadBreadcrumb = New RadBreadcrumb()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radbreadcrumb-history-getting_history_items-vb
            Dim historyItem = TryCast(radBreadCrumb.HistoryItems(0), RadBreadcrumbBarItem)
            ' << radbreadcrumb-history-getting_history_items-vb
        End Sub


    End Class
End Namespace
