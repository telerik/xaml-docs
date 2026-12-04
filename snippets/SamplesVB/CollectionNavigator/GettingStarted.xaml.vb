Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.CollectionNavigator
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class MyViewModel
        Private _Clubs As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.CollectionNavigator.Club)

        Public Property Clubs As ObservableCollection(Of Club)
            Get
                Return _Clubs
            End Get
            Private Set(value As ObservableCollection(Of Club))
                _Clubs = value
            End Set
        End Property

        Public Sub New()
            Clubs = New ObservableCollection(Of Club)()
        End Sub
    End Class

    Public Class Club
        Public Property Name As String
    End Class
End Namespace
