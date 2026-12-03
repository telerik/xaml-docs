Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataInMemoryDate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-populating-with-data-in-memory-date-block_1-vb
    Public Class Car
        Public Sub New()
        End Sub

        Public Sub New(name As String, description As String)
            Me.Name = name
            Me.Description = description
        End Sub

        Public Property Name As String

        Public Property Description As String
    End Class
    ' << radgridview-populating-with-data-in-memory-date-block_1-vb

    ' >> radgridview-populating-with-data-in-memory-date-block_2-vb
    Public Class RadGridViewSampleData
        Public Sub New()
            Cars = New ObservableCollection(Of Car)()
            Cars.Add(New Car("BMW", "A german luxury car."))
            Cars.Add(New Car("Porsche", "A german sports car."))
            Cars.Add(New Car("Citroen", "A french luxury car."))
            Cars.Add(New Car("Renault", "A french family car."))
        End Sub

        Public Property Cars As ObservableCollection(Of Car)
    End Class
    ' << radgridview-populating-with-data-in-memory-date-block_2-vb
End Namespace
