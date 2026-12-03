Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class PopulatingWithDataMvvmSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radtimebar-populating-with-data-mvvm-support-block_2-vb
    Public Class ExampleViewModel
        Inherits ViewModelBase
        Private periodStartField As Date
        Private periodEndField As Date
        Private dataField As IEnumerable(Of Double)
        Private visiblePeriodStartField As Date
        Private visiblePeriodEndField As Date

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property PeriodStart As Date
            Get
                Return periodStartField
            End Get
            Set(value As Date)
                If periodStartField = value Then Return

                periodStartField = value
                OnPropertyChanged("PeriodStart")
            End Set
        End Property

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property PeriodEnd As Date
            Get
                Return periodEndField
            End Get
            Set(value As Date)
                If periodEndField = value Then Return

                periodEndField = value
                OnPropertyChanged("PeriodEnd")
            End Set
        End Property

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property VisiblePeriodStart As Date
            Get
                Return visiblePeriodStartField
            End Get
            Set(value As Date)
                If visiblePeriodStartField = value Then Return

                visiblePeriodStartField = value
                OnPropertyChanged("VisiblePeriodStart")
            End Set
        End Property

        <TypeConverter(GetType(DateTimeTypeConverter))>
        Public Property VisiblePeriodEnd As Date
            Get
                Return visiblePeriodEndField
            End Get
            Set(value As Date)
                If visiblePeriodEndField = value Then Return

                visiblePeriodEndField = value
                OnPropertyChanged("VisiblePeriodEnd")
            End Set
        End Property

        Public ReadOnly Property Data As IEnumerable(Of Double)
            Get
                If dataField Is Nothing Then
                    Dim r As Random = New Random()
                    Dim collection As List(Of Double) = New List(Of Double)()
                    Dim [date] = PeriodStart

                    While [date] <= PeriodEnd
                        collection.Add(r.Next(0, 100))
                        [date] = [date].AddDays(1)
                    End While
                    dataField = collection
                End If
                Return dataField
            End Get
        End Property
    End Class
    ' << radtimebar-populating-with-data-mvvm-support-block_2-vb
End Namespace
