Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesResources
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private scheduleView As RadScheduleView = New RadScheduleView()

        Private Sub ConfigureResources()
            ' >> radscheduleview-features-resources-block_7-vb
            Dim locationResource As ResourceType = New ResourceType("Location")
            locationResource.Resources.Add(New Resource("Room 1"))
            locationResource.Resources.Add(New Resource("Room 2"))
            locationResource.Resources.Add(New Resource("Room 3"))

            scheduleView.ResourceTypesSource = New ResourceTypeCollection From {
    locationResource
}

            Dim groupDescription As GroupDescriptionCollection = New GroupDescriptionCollection From {
    New DateGroupDescription(),
    New ResourceGroupDescription With {
                .ResourceType = "Location"
            }
}

            scheduleView.GroupDescriptionsSource = groupDescription
            ' << radscheduleview-features-resources-block_7-vb
        End Sub

    End Class
End Namespace
