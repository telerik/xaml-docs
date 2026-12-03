Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class HowToUseInGrid
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatetimepicker-how-to-use-in-grid-block_1-vb
        Public Class Club
            Public Sub New(name As String, established As Date, stadiumCapacity As Integer)
                Me.Name = name
                Me.Established = established
                Me.StadiumCapacity = stadiumCapacity
            End Sub
            Public Property Name As String
            Public Property Established As Date?
            Public Property StadiumCapacity As Integer
            Public Shared Function GetClubs() As IEnumerable(Of Club)
                Dim clubs As ObservableCollection(Of Club) = New ObservableCollection(Of Club)()
                clubs.Add(New Club("Liverpool", New DateTime(1892, 1, 1), 45362))
                clubs.Add(New Club("Manchester Utd.", New DateTime(1878, 1, 1), 76212))
                clubs.Add(New Club("Chelsea", New DateTime(1905, 1, 1), 42055))
                clubs.Add(New Club("Arsenal", New DateTime(1886, 1, 1), 60355))
                Return clubs
            End Function
        End Class
        ' << raddatetimepicker-how-to-use-in-grid-block_1-vb

        Private Sub Block3Method()
            ' >> raddatetimepicker-how-to-use-in-grid-block_3-vb
            Me.radGridView.ItemsSource = Club.GetClubs()
            ' << raddatetimepicker-how-to-use-in-grid-block_3-vb
        End Sub
    End Class
End Namespace
