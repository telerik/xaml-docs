Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToHowtoBindHierarchicalDataStyleBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_2-vb
        Public Class Person
            Public Sub New()
            End Sub
            Public Property Name As String
            Public Property Selected As Boolean
        End Class
        ' << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_2-vb

        ' >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_4-vb
        Public Class Department
            Public Sub New()
                Employees = New List(Of Person)()
            End Sub
            Public Property Name As String
            Public Property Selected As Boolean
            Public Property Expanded As Boolean
            Public Property Employees As List(Of Person)
        End Class
        ' << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_4-vb

        ' >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_6-vb
        Public Class Organization
            Public Sub New()
                Departments = New List(Of Department)()
            End Sub
            Public Property Name As String
            Public Property Selected As Boolean
            Public Property Expanded As Boolean
            Public Property Departments As List(Of Department)
        End Class
        ' << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_6-vb

        ' >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_8-vb
        Public Class DataSource
            Inherits List(Of Organization)
            Public Sub New()
                Dim telerik As Organization = New Organization() With {
    .Name = "Telerik"
}
                Dim silverlight As Department = New Department() With {
    .Name = "Silverlight"
}
                Dim wpf As Department = New Department() With {
    .Name = "WPF"
}
                telerik.Departments.Add(silverlight)
                telerik.Departments.Add(wpf)
                silverlight.Employees.Add(New Person() With {
    .Name = "John"
})
                silverlight.Employees.Add(New Person() With {
    .Name = "Ben"
})
                silverlight.Employees.Add(New Person() With {
    .Name = "Ann"
})
                wpf.Employees.Add(New Person() With {
    .Name = "Karoline"
})
                wpf.Employees.Add(New Person() With {
    .Name = "Simone"
})
                wpf.Employees.Add(New Person() With {
    .Name = "Eduard"
})
                Add(telerik)
            End Sub
        End Class
        ' << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_8-vb

    End Class

    Friend Class DataSource
    End Class

    Friend Class Person

    End Class
    Friend Class Department

    End Class
    Friend Class Organization

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoBindHierarchicalDataStyleBindingBlock14

    Public Class DataSource
        Inherits List(Of HowToHowtoBindHierarchicalDataStyleBinding.Organization)
        ' >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_15-vb
        Public Sub New()
            Dim telerik As HowToHowtoBindHierarchicalDataStyleBinding.Organization = New HowToHowtoBindHierarchicalDataStyleBinding.Organization() With {
    .Name = "Telerik",
    .Expanded = True,
    .Selected = False
}
            Dim silverlight As HowToHowtoBindHierarchicalDataStyleBinding.Department = New HowToHowtoBindHierarchicalDataStyleBinding.Department() With {
    .Name = "Silverlight",
    .Expanded = True,
    .Selected = False
}
            Dim wpf As HowToHowtoBindHierarchicalDataStyleBinding.Department = New HowToHowtoBindHierarchicalDataStyleBinding.Department() With {
    .Name = "WPF",
    .Expanded = False,
    .Selected = False
}
            telerik.Departments.Add(silverlight)
            telerik.Departments.Add(wpf)
            silverlight.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "John",
    .Selected = True
})
            silverlight.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "Ben",
    .Selected = False
})
            silverlight.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "Ann",
    .Selected = False
})
            wpf.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "Karoline",
    .Selected = False
})
            wpf.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "Simone",
    .Selected = False
})
            wpf.Employees.Add(New HowToHowtoBindHierarchicalDataStyleBinding.Person() With {
    .Name = "Eduard",
    .Selected = False
})
            Add(telerik)
        End Sub
        ' << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_15-vb
    End Class
End Namespace
