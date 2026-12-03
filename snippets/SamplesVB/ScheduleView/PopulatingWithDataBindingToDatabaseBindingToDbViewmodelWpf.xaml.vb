Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.Specialized
Imports System.Linq
Imports System.Data.Entity

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class PopulatingWithDataBindingToDatabaseBindingToDbViewmodelWpf
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ResourceTypes As List(Of SqlResourceType) = New List(Of SqlResourceType)()
        Private TimeMarkers As List(Of SqlTimeMarker) = New List(Of SqlTimeMarker)()
        Private Categories As List(Of SqlCategory) = New List(Of SqlCategory)()

        ' >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_2-vb
        Private Sub OnSaveExecuted(param As Object)
            Call ScheduleViewRepository.SaveData()
        End Sub
        Public Shared Function SaveData() As Boolean
            Return ScheduleViewRepository.Context.SaveChanges() > 0
        End Function
        ' << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_2-vb

        ' >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_3-vb
        Private Sub LoadData()
            ResourceTypes.AddRange(ScheduleViewRepository.Context.SqlResourceTypes)

            TimeMarkers.AddRange(ScheduleViewRepository.Context.TimeMarkers)

            Categories.AddRange(ScheduleViewRepository.Context.Categories)
        End Sub
        ' << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_3-vb

        ' >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_4-vb
        Private Sub OnAppointmentsCollectionChanged(sender As Object, e As NotifyCollectionChangedEventArgs)
            If e.Action = NotifyCollectionChangedAction.Add Then
                Dim app = If(e.NewItems Is Nothing, Nothing, TryCast(e.NewItems(0), SqlAppointment))
                If app IsNot Nothing AndAlso app.EntityState = EntityState.Added Then
                    ScheduleViewRepository.Context.AddToSqlAppointments(app)
                End If
            ElseIf e.Action = NotifyCollectionChangedAction.Remove Then
                Dim app = If(e.OldItems Is Nothing, Nothing, TryCast(e.OldItems(0), SqlAppointment))
                If app IsNot Nothing AndAlso ScheduleViewRepository.Context.SqlAppointments.Any(Function(a) a.SqlAppointmentId = app.SqlAppointmentId) Then
                    If app.RecurrenceRule IsNot Nothing Then
                        Dim tempList = app.RecurrenceRule.Exceptions.ToList()

                        For Each item In tempList
                            ScheduleViewRepository.Context.SqlExceptionOccurrences.DeleteObject(item)
                        Next
                    End If

                    Dim tempAppList = ScheduleViewRepository.Context.SqlAppointmentResources.ToList()

                    For Each item In tempAppList
                        ScheduleViewRepository.Context.SqlAppointmentResources.DeleteObject(item)
                    Next

                    ScheduleViewRepository.Context.SqlAppointments.DeleteObject(app)
                End If
            End If
        End Sub
        ' << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_4-vb

        Public Class ScheduleViewRepository
            Private Shared _Context As WpfApplication.SamplesCS.ScheduleView.PopulatingWithDataBindingToDatabaseBindingToDbViewmodelWpf.ScheduleViewDataContext

            Public Shared Property Context As ScheduleViewDataContext
                Get
                    Return _Context
                End Get
                Friend Set(value As ScheduleViewDataContext)
                    _Context = value
                End Set
            End Property

            Public Shared Function SaveData() As Boolean
                Return Context.SaveChanges() > 0
            End Function
        End Class

        Public Class ScheduleViewDataContext
            Public Property SqlResourceTypes As SqlEntitySet(Of SqlResourceType) = New SqlEntitySet(Of SqlResourceType)()
            Public Property TimeMarkers As SqlEntitySet(Of SqlTimeMarker) = New SqlEntitySet(Of SqlTimeMarker)()
            Public Property Categories As SqlEntitySet(Of SqlCategory) = New SqlEntitySet(Of SqlCategory)()
            Public Property SqlAppointments As SqlEntitySet(Of SqlAppointment) = New SqlEntitySet(Of SqlAppointment)()
            Public Property SqlExceptionOccurrences As SqlEntitySet(Of SqlExceptionOccurrence) = New SqlEntitySet(Of SqlExceptionOccurrence)()
            Public Property SqlAppointmentResources As SqlEntitySet(Of SqlAppointmentResource) = New SqlEntitySet(Of SqlAppointmentResource)()

            Public Sub AddToSqlAppointments(appointment As SqlAppointment)
                SqlAppointments.Add(appointment)
            End Sub

            Public Function SaveChanges() As Integer
                Return 0
            End Function
        End Class

        Public Class SqlEntitySet(Of T)
            Inherits List(Of T)
            Public Sub DeleteObject(item As T)
                Remove(item)
            End Sub
        End Class

        Public Class SqlResourceType
        End Class

        Public Class SqlTimeMarker
        End Class

        Public Class SqlCategory
        End Class

        Public Class SqlAppointment
            Public Property SqlAppointmentId As Integer
            Public Property EntityState As EntityState
            Public Property RecurrenceRule As SqlRecurrenceRule
        End Class

        Public Class SqlRecurrenceRule
            Public Property Exceptions As List(Of SqlExceptionOccurrence) = New List(Of SqlExceptionOccurrence)()
        End Class

        Public Class SqlExceptionOccurrence
        End Class

        Public Class SqlAppointmentResource
        End Class
    End Class
End Namespace
