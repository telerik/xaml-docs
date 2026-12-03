Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-grouping-block_2-vb
            Dim employee As Employee = New Employee() With {
    .FirstName = "Nancy",
    .LastName = "Davolio",
    .Title = "Sales Representative",
    .HomePhone = "(206) 555-9857"
}
            Me.PropertyGrid1.Item = employee
            ' << radpropertygrid-features-grouping-block_2-vb

            ' >> radpropertygrid-features-grouping-block_3-vb
            Me.PropertyGrid1.ExpandGroup("Group Name")
            ' << radpropertygrid-features-grouping-block_3-vb

            ' >> radpropertygrid-features-grouping-block_4-vb
            Me.PropertyGrid1.CollapseGroup("Group Name")
            ' << radpropertygrid-features-grouping-block_4-vb

            ' >> radpropertygrid-features-grouping-block_5-vb
            Me.PropertyGrid1.ExpandAllGroups()
            ' << radpropertygrid-features-grouping-block_5-vb

            ' >> radpropertygrid-features-grouping-block_6-vb
            Me.PropertyGrid1.CollapseAllGroups()
            ' << radpropertygrid-features-grouping-block_6-vb

            ' >> radpropertygrid-features-grouping-block_7-vb
            Me.PropertyGrid1.GroupDefinitions.SuspendNotifications()
            ' Execute additional logic
            Me.PropertyGrid1.GroupDefinitions.ResumeNotifications()
            ' << radpropertygrid-features-grouping-block_7-vb

            ' >> radpropertygrid-features-grouping-block_8-vb
            Me.PropertyGrid1.AutoExpandGroups = False
            ' << radpropertygrid-features-grouping-block_8-vb
        End Sub

        Private Class Employee
            Public Sub New()
            End Sub

            Public Property FirstName As String
            Public Property LastName As String
            Public Property Title As String
            Public Property HomePhone As String
        End Class
    End Class
End Namespace
