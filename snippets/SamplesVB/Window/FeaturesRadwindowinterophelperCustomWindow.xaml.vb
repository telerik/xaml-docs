Imports Telerik.Windows.Controls

Namespace ProjectNamespace
    ' >> radwindow-features-radwindowinterophelper-block_5-vb
    Public Partial Class CustomWindow
        Inherits RadWindow
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Protected Overrides Function ShouldShowInTaskSwitcher() As Boolean
            Return False
        End Function
    End Class
    ' << radwindow-features-radwindowinterophelper-block_5-vb
End Namespace
