Imports System.Windows
Imports System.ComponentModel
Imports System.Collections
Imports System

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerSqlGeospatialData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub reader_PreviewReadCompleted(sender As Object, e As Telerik.Windows.Controls.Map.PreviewReadShapesCompletedEventArgs)

        End Sub
    End Class
    ' >> radmap-features-information-layer-sql-geospatial-data-block_3-vb
    Public Class DomainServiceContext
        Implements INotifyPropertyChanged
        Private domainService1Context As DomainService1 = New DomainService1()
        Private locationsWKTsField As IEnumerable
        Public Overloads Property LocationsWKTs As IEnumerable
            Get
                If locationsWKTsField Is Nothing Then
                    Dim loadOp = domainService1Context.Load(domainService1Context.GetLocationsWKTsQuery())
                    loadOp.Completed = DirectCast([Delegate].Combine(loadOp.Completed, New EventHandler(AddressOf loadOp_Completed)), EventHandler)
                End If
                Return locationsWKTsField
            End Get
            Set(value As IEnumerable)
                locationsWKTsField = value
                OnPropertyChanged("LocationsWKTs")
            End Set
        End Property
        Private Sub loadOp_Completed(sender As Object, e As EventArgs)
            Dim loadOp = TryCast(sender, LoadOperation)
            If loadOp IsNot Nothing Then
                LocationsWKTs = loadOp.Entities
            End If
        End Sub

        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Private Sub OnPropertyChanged(name As String)
            Dim handler = PropertyChangedEvent
            If handler IsNot Nothing Then
                handler(Me, New PropertyChangedEventArgs(name))
            End If
        End Sub
    End Class
    ' << radmap-features-information-layer-sql-geospatial-data-block_3-vb
    Friend Class DomainService1
        Friend Function GetLocationsWKTsQuery() As LoadOperation
            Throw New NotImplementedException()
        End Function

        Friend Function Load(v As Object) As LoadOperation
            Throw New NotImplementedException()
        End Function
    End Class
    Friend Class LoadOperation
        Private _Entities As System.Collections.IEnumerable, _Completed As System.EventHandler

        Public Property Entities As IEnumerable
            Get
                Return _Entities
            End Get
            Friend Set(value As IEnumerable)
                _Entities = value
            End Set
        End Property

        Public Property Completed As EventHandler
            Get
                Return _Completed
            End Get
            Friend Set(value As EventHandler)
                _Completed = value
            End Set
        End Property
    End Class
    Friend Class Database1Entities

    End Class
End Namespace
