Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcombobox-getting-started-example_4_simple_business_class-vb
        Public Class Car
            Public Property Make As String
            Public Property Model As String

            Public Sub New(make As String, model As String)
                Me.Make = make
                Me.Model = model
            End Sub
        End Class
        ' << radcombobox-getting-started-example_4_simple_business_class-vb

        ' >> radcombobox-getting-started-example_5_view_model_containing_observablecollection_of_sample_data-vb
        Public Class MyViewModel
            Private carsField As ObservableCollection(Of Car)

            Public ReadOnly Property Cars As ObservableCollection(Of Car)
                Get
                    If carsField Is Nothing Then
                        carsField = CreateCars()
                    End If
                    Return carsField
                End Get
            End Property

            Private Function CreateCars() As ObservableCollection(Of Car)
                Dim cars As ObservableCollection(Of Car) = New ObservableCollection(Of Car)() From {
    New Car("Opel", "Vectra"),
    New Car("Ford", "Focus"),
    New Car("Fiat", "Bravo")
}
                Return cars
            End Function
        End Class
        ' << radcombobox-getting-started-example_5_view_model_containing_observablecollection_of_sample_data-vb
    End Class

    Public Class MyViewModel
        Public Property Cars As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()
    End Class
End Namespace
