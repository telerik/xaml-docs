Imports System.Windows
Imports Telerik.Windows.Data
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingHowToGenericDescriptor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-sorting-how-to-generic-descriptor-example_2_create_a_generic_sortdescriptor-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim descriptor = New SortDescriptor(Of Club, Integer) With {
    .SortingExpression = Function(c) c.StadiumCapacity,
    .SortDirection = ListSortDirection.Descending
}

            Me.clubsGrid.SortDescriptors.Add(descriptor)
        End Sub
        ' << radgridview-sorting-how-to-generic-descriptor-example_2_create_a_generic_sortdescriptor-vb
    End Class

    Public Class Club
        Private _Name As String
        Public Sub New()
        End Sub

        Public Sub New(name As String)
            Me.Name = name
        End Sub

        Public Property Established As Date
        Public Property StadiumCapacity As Integer
        Public Property Period As Integer
        Public Property FirstHalfSeasonNumberOfGoals As Double
        Public Property SecondHalfSeasonNumberOfGoals As Double

        Public Property Name As String
            Get
                Return _Name
            End Get
            Friend Set(value As String)
                _Name = value
            End Set
        End Property
    End Class
End Namespace
