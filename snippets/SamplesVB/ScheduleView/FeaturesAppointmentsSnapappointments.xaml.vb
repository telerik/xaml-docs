Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesAppointmentsSnapappointments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-appointments-snapappointments-block_3-vb
        ' >> radscheduleview-features-appointments-snapappointments-block_4-vb
        Public Class CustomSnapBehavior
            Inherits SnapBehavior
            Public Overrides Function SnapEnd(snapData As SnapData, timeToSnap As Date) As Date
                Throw New NotImplementedException()
            End Function

            Public Overrides Function SnapStart(snapData As SnapData, timeToSnap As Date) As Date
                Throw New NotImplementedException()
            End Function

            Protected Overrides Function CreateInstanceCore() As Freezable
                Throw New NotImplementedException()
            End Function
        End Class
        ' << radscheduleview-features-appointments-snapappointments-block_3-vb



    End Class

    Public Class CustomSnapBehavior
        Inherits SnapBehavior

        Public Overrides Function SnapEnd(snapData As SnapData, timeToSnap As Date) As Date
            If timeToSnap >= snapData.OriginalData.End Then
                Return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, True)
            Else
                Return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, False)
            End If
        End Function

        Public Overrides Function SnapStart(snapData As SnapData, timeToSnap As Date) As Date
            If timeToSnap >= snapData.OriginalData.End Then
                Return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, True)
            Else
                Return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, False)
            End If
        End Function

        Public Shared Function SnapToTimeSpan(timeSpan As TimeSpan, timeToSnap As Date, roundToBiggestNumber As Boolean) As Date
            Dim difference = timeToSnap.Ticks Mod timeSpan.Ticks
            If roundToBiggestNumber Then
                Return timeToSnap.AddTicks(timeSpan.Ticks - difference)
            End If

            Return timeToSnap.AddTicks(-difference)
        End Function

        Protected Overrides Function CreateInstanceCore() As Freezable
            Return New CustomSnapBehavior()
        End Function
    End Class
    ' << radscheduleview-features-appointments-snapappointments-block_4-vb
End Namespace
