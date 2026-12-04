Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesIndexerSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-indexer-support-block_1-vb
        Public Class League
            Public Property Name As String
            Public Property Clubs As ObservableCollection(Of Club)
            Public Property ClubsDictionary As Dictionary(Of String, Club)
        End Class
        Public Class Club
            Public Property Name As String
            Public Property Established As Date
            Public Property StadiumCapacity As Integer
            Public Property Players As ObservableCollection(Of Player)
            Default Public ReadOnly Property Item(index As Integer) As Player
                Get
                    Return Players.First(Function(x) x.Number = index)
                End Get
            End Property
        End Class
        Public Class Player
            Public Property Name As String
            Public Property Number As Integer
            Public Property Position As String
        End Class
        ' << radpropertygrid-features-indexer-support-block_1-vb

    End Class
End Namespace
