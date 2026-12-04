Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class PopulatingWithDataImplementingViewModel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-populating-with-data-implementing-view-model-block_3-vb
        Public Class MyViewModel
        End Class
        ' << radscheduleview-populating-with-data-implementing-view-model-block_3-vb

        ' >> radscheduleview-populating-with-data-implementing-view-model-block_5-vb
        Private appointmentsField As ObservableCollection(Of Appointment)
        Private resourceTypes As ObservableCollection(Of ResourceType)
        Public Property Appointments As ObservableCollection(Of Appointment)
            Get
                Return appointmentsField
            End Get
            Set(value As ObservableCollection(Of Appointment))
                appointmentsField = value
            End Set
        End Property
        Public Property ResourcesTypes As ObservableCollection(Of ResourceType)
            Get
                Return resourceTypes
            End Get
            Set(value As ObservableCollection(Of ResourceType))
                resourceTypes = value
            End Set
        End Property
        ' << radscheduleview-populating-with-data-implementing-view-model-block_5-vb

        ' >> radscheduleview-populating-with-data-implementing-view-model-block_7-vb
        Private Function GenerateResourceTypes() As ObservableCollection(Of ResourceType)
            Dim result As ObservableCollection(Of ResourceType) = New ObservableCollection(Of ResourceType)()

            Dim roomType As ResourceType = New ResourceType("Room")
            Dim room102 As Resource = New Resource("Room 102")
            Dim room203 As Resource = New Resource("Room 203")
            Dim room406 As Resource = New Resource("Room 406")
            roomType.Resources.Add(room102)
            roomType.Resources.Add(room203)
            roomType.Resources.Add(room406)

            Dim speakerType As ResourceType = New ResourceType("Speaker")
            Dim tomSpeaker As Resource = New Resource("Tom")
            Dim peterSpeaker As Resource = New Resource("Peter")
            speakerType.Resources.Add(tomSpeaker)
            speakerType.Resources.Add(peterSpeaker)

            result.Add(roomType)
            result.Add(speakerType)
            Return result
        End Function
        ' << radscheduleview-populating-with-data-implementing-view-model-block_7-vb

        ' >> radscheduleview-populating-with-data-implementing-view-model-block_9-vb
        Public Sub SetData()
            resourceTypes = GenerateResourceTypes()
            appointmentsField = New ObservableCollection(Of Appointment)()
        End Sub
        ' << radscheduleview-populating-with-data-implementing-view-model-block_9-vb

        Private Sub SetDataContext()
            ' >> radscheduleview-populating-with-data-implementing-view-model-block_12-vb
            DataContext = New MyViewModel()
            ' << radscheduleview-populating-with-data-implementing-view-model-block_12-vb
        End Sub

    End Class
End Namespace
