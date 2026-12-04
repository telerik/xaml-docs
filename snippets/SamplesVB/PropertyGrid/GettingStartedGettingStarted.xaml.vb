Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class GettingStartedGettingStarted
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-getting-started-getting-started-block_2-vb
            Me.PropertyGrid1.Item = New Employee() With {
    .FirstName = "Sarah",
    .LastName = "Blake",
    .Occupation = "Supplied Manager",
    .StartingDate = New DateTime(2005, 04, 12),
    .IsMarried = True,
    .Salary = 3500,
    .Gender = Gender.Female
}
            ' << radpropertygrid-getting-started-getting-started-block_2-vb
        End Sub

        Private Class Employee
            Public Sub New()
            End Sub

            Public Property FirstName As String
            Public Property LastName As String
            Public Property Occupation As String
            Public Property StartingDate As Date
            Public Property IsMarried As Boolean
            Public Property Salary As Integer
            Public Property Gender As Object
        End Class

        Private Class Gender
            Private Shared _Female As Object

            Public Shared Property Female As Object
                Get
                    Return _Female
                End Get
                Friend Set(value As Object)
                    _Female = value
                End Set
            End Property
        End Class
    End Class
End Namespace
