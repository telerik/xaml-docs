Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesGridviewNewRow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-features-gridview-new-row-defining_the_underlying_object_and_view_model-vb
    Public Class Person
        'Expose an empty constructor to create a new row
        Public Sub New()
        End Sub

        Public Property Name As String
        Public Property Age As Integer
        Public Property Country As String
    End Class

    Public Class MainViewModel
        Public Sub New()
            People = New ObservableCollection(Of Person)() From {
    New Person() With {
    .Name = "Jack",
    .Age = 25
},
    New Person() With {
    .Name = "Nick",
    .Age = 35
},
    New Person() With {
    .Name = "Mike",
    .Age = 45
}
}
        End Sub

        Public Property People As ObservableCollection(Of Person)
    End Class
    ' << radgridview-features-gridview-new-row-defining_the_underlying_object_and_view_model-vb
End Namespace
