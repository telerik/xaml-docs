Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesUnboundMode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-unbound-mode-block_1-vb
        Public Class Employee
            Public Property Name As String
            Public Property HireDate As Date
            Public Property Department As Department
        End Class
        Public Class Department
            Public Property Name As String
            Public Property ID As Integer
        End Class
        ' << radpropertygrid-features-unbound-mode-block_1-vb

        ' >> radpropertygrid-features-unbound-mode-block_2-vb
        Private Sub SetModel()
            Me.rpg.Item = New Employee() With {
    .Name = "Nancy Davolio",
    .HireDate = Date.Now,
                    .Department = New Department() With {
        .ID = 1,
        .Name = "US Department"
    }
}
        End Sub


        ' << radpropertygrid-features-unbound-mode-block_2-vb

    End Class
End Namespace
