Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class StylesAndTemplatesStylingGroups
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-styles-and-templates-styling-groups-block_3-vb
            Dim employee As Employee = New Employee() With {
    .FirstName = "Nancy",
    .LastName = "Porter",
    .Title = "Sales Representative",
    .HomePhone = "0088 888 3433"
}
            Me.PropertyGrid.Item = employee
            ' << radpropertygrid-styles-and-templates-styling-groups-block_3-vb
        End Sub

        ' >> radpropertygrid-styles-and-templates-styling-groups-block_1-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Title As String
            Public Property HomePhone As String
        End Class
        ' << radpropertygrid-styles-and-templates-styling-groups-block_1-vb



    End Class
End Namespace
