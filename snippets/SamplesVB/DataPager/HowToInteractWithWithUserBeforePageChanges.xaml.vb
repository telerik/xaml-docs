Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DataPager
    Public Partial Class HowToInteractWithWithUserBeforePageChanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatapager-how-to-interact-with-with-user-before-page-changes-block_2-vb

        Private myCondition As Boolean
        Private Sub radDataPager_PageIndexChanging(sender As Object, e As PageIndexChangingEventArgs)
            If myCondition Then
                Dim result = MessageBox.Show("There is unsaved data! Are you sure you want to continue?", "Confirm", MessageBoxButton.OKCancel)
                If result = MessageBoxResult.Cancel Then
                    e.Cancel = True
                End If
            End If
        End Sub
        ' << raddatapager-how-to-interact-with-with-user-before-page-changes-block_2-vb
    End Class
End Namespace
