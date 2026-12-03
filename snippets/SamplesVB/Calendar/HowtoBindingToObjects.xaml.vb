Imports System.ComponentModel
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class HowtoBindingToObjects
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcalendar-howto-binding-to-objects-block_2-vb
        Public Partial Class Default_Cs
            Inherits UserControl
            Private myOrderInfo As OrderInfo
            Public Sub New()
                myOrderInfo = New OrderInfo() With {
    .ArrivalDate = Date.Today.AddDays(3),
    .ProductName = "Good CDs"
}
                ' The object is set as data context of a parent of the controls, this way 
                ' it appears both in the TextBlock and the Calendar.
                DataContext = myOrderInfo
            End Sub
            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                If myOrderInfo.ArrivalDate.HasValue Then
                    myOrderInfo.ArrivalDate = myOrderInfo.ArrivalDate.Value.AddDays(1)
                End If
            End Sub
        End Class

        ''' <summary>
        ''' The business object that will be bound to the control.
        ''' </summary>
        Public Class OrderInfo
            Implements INotifyPropertyChanged
            Private arrivalDateField As Date?
            ''' <summary>
            ''' Gets or sets the date on which the delivery is expected to arrive.
            ''' </summary>
            Public Property ArrivalDate As Date?
                Get
                    Return arrivalDateField
                End Get
                Set(value As Date?)
                    If arrivalDateField <> value Then
                        arrivalDateField = value
                        OnPropertyChanged("ArrivalDate")
                    End If
                End Set
            End Property

            Private productNameField As String
            ''' <summary>
            ''' Gets or sets the name of the product.
            ''' </summary>
            Public Property ProductName As String
                Get
                    Return productNameField
                End Get
                Set(value As String)
                    If Not Equals(productNameField, value) Then
                        productNameField = value
                        OnPropertyChanged("ProductName")
                    End If
                End Set
            End Property
            ''' <summary>
            '''     Called when the value of a property changes.
            ''' </summary>
            ''' <paramname="propertyName">The name of the property that has changed.</param>
            Protected Overridable Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
            ''' <summary>
            '''     Raised when the value of one of the properties changes.
            ''' </summary>
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
        End Class
        ' << radcalendar-howto-binding-to-objects-block_2-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)

        End Sub
    End Class
End Namespace
