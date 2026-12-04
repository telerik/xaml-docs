Imports System.Windows
Imports System.ServiceModel
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System
Imports System.Linq

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class PopulatingWithDataPopulatingTimebarFromWcfServiceWithLinqToSql
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_2-vb
        <ServiceContract>
        Public Interface IService
            <OperationContract>
            Function GetTimeBarData() As List(Of SampleTable)
        End Interface
        ' << radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_2-vb

        ' >> radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_4-vb
        Public Class Service
            Implements IService
            Public Function GetTimeBarData() As List(Of SampleTable) Implements IService.GetTimeBarData
                Dim context As TimeBarSampleDataContext = New TimeBarSampleDataContext()

                Dim data = (From tb In context.SampleTables Select tb).ToList()
                Return data
            End Function
        End Class
        ' << radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_4-vb

    End Class

    ' >> radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_7-vb
    Public Class ViewModel
        Implements INotifyPropertyChanged
        Private _StartDate As Date = Date.MinValue
        Private _EndDate As Date = Date.MinValue
        Private _VisibleStartDate As Date = Date.MinValue
        Private _VisibleEndDate As Date = Date.MinValue
        Private _SelectionStartDate As Date = Date.MinValue
        Private _SelectionEndDate As Date = Date.MinValue

        Public Sub New()
            ' Create a new instance of the web service and get the data from the table
            Dim service As ServiceClient = New ServiceClient()
            AddHandler service.GetTimeBarDataCompleted, New EventHandler(Of GetTimeBarDataCompletedEventArgs)(AddressOf service_GetTimeBarDataCompleted)
            service.GetTimeBarDataAsync()
        End Sub

        Private Sub service_GetTimeBarDataCompleted(sender As Object, e As GetTimeBarDataCompletedEventArgs)
            Dim dataCollection As List(Of SampleTable) = New List(Of SampleTable)(e.Result)
            If dataCollection IsNot Nothing Then
                Dim data = dataCollection.Where(Function(d) d.Id = 1).FirstOrDefault()
                SetDataContent(data)
            End If
        End Sub

        Private Sub SetDataContent(data As SampleTable)
            StartDate = data.PeriodStart.Value
            EndDate = data.PeriodEnd.Value
            VisibleStartDate = data.VisiblePeriodStart.Value
            VisibleEndDate = data.VisiblePeriodEnd.Value
            SelectionStartDate = data.SelectionStart.Value
            SelectionEndDate = data.SelectionEnd.Value
        End Sub

        Public Property StartDate As Date
            Get
                Return _StartDate
            End Get
            Set(value As Date)

                If _StartDate = value Then Return

                _StartDate = value
                RaisePropertyChanged("StartDate")
            End Set
        End Property

        Public Property EndDate As Date
            Get
                Return _EndDate
            End Get
            Set(value As Date)
                If _EndDate = value Then Return

                _EndDate = value
                RaisePropertyChanged("EndDate")
            End Set
        End Property

        Public Property VisibleStartDate As Date
            Get
                Return _VisibleStartDate
            End Get
            Set(value As Date)

                If _VisibleStartDate = value Then Return

                _VisibleStartDate = value
                RaisePropertyChanged("VisibleStartDate")
            End Set
        End Property

        Public Property VisibleEndDate As Date
            Get
                Return _VisibleEndDate
            End Get
            Set(value As Date)

                If _VisibleEndDate = value Then Return

                _VisibleEndDate = value
                RaisePropertyChanged("VisibleEndDate")
            End Set
        End Property

        Public Property SelectionStartDate As Date
            Get
                Return _SelectionStartDate
            End Get
            Set(value As Date)

                If _SelectionStartDate = value Then Return

                _SelectionStartDate = value
                RaisePropertyChanged("SelectionStartDate")
            End Set
        End Property

        Public Property SelectionEndDate As Date
            Get
                Return _SelectionEndDate
            End Get
            Set(value As Date)

                If _SelectionEndDate = value Then Return

                _SelectionEndDate = value
                RaisePropertyChanged("SelectionEndDate")
            End Set
        End Property

        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Public Sub RaisePropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class
    ' << radtimebar-populating-with-data-populating-timebar-from-wcf-service-with-linq-to-sql-block_7-vb

    Public Class SampleTable
        Public Property Id As Integer
        Public Property PeriodStart As Date?
        Public Property PeriodEnd As Date?
        Public Property VisiblePeriodStart As Date?
        Public Property VisiblePeriodEnd As Date?
        Public Property SelectionStart As Date?
        Public Property SelectionEnd As Date?
    End Class

    Public Class TimeBarSampleDataContext
        Public Property SampleTables As List(Of SampleTable) = New List(Of SampleTable)()
    End Class

    Public Class GetTimeBarDataCompletedEventArgs
        Inherits EventArgs
        Public Property Result As List(Of SampleTable)
    End Class

    Public Class ServiceClient
        Public Event GetTimeBarDataCompleted As EventHandler(Of GetTimeBarDataCompletedEventArgs)

        Public Sub GetTimeBarDataAsync()
            RaiseEvent GetTimeBarDataCompleted(Me, New GetTimeBarDataCompletedEventArgs())
        End Sub
    End Class
End Namespace
