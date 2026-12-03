Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Collections.Generic
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class PopulatingWithDataDataBindingSupportOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-populating-with-data-data-binding-support-overview-block_1-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            Private appointmentsField As ObservableCollection(Of Appointment)
            Public ReadOnly Property Appointments As ObservableCollection(Of Appointment)
                Get
                    If appointmentsField Is Nothing Then
                        appointmentsField = CreateAppointments()
                    End If
                    Return appointmentsField
                End Get
            End Property

            Private Function CreateAppointments() As ObservableCollection(Of Appointment)
                Dim apps = New ObservableCollection(Of Appointment)()

                Dim app1 = New Appointment With {
    .Subject = "Front-End Meeting",
    .Start = Date.Today.AddHours(9),
    .[End] = Date.Today.AddHours(10)
}
                apps.Add(app1)

                Dim app2 = New Appointment With {
    .Subject = "Planning Meeting",
    .Start = Date.Today.AddHours(11),
    .[End] = Date.Today.AddHours(12)
}
                apps.Add(app2)

                Return apps
            End Function
        End Class
        ' << radscheduleview-populating-with-data-data-binding-support-overview-block_1-vb

        ' >> radscheduleview-populating-with-data-data-binding-support-overview-block_3-vb
        Private resourceTypesSourceField As ObservableCollection(Of ResourceType)
        Public ReadOnly Property ResourceTypesSource As ObservableCollection(Of ResourceType)
            Get
                If resourceTypesSourceField Is Nothing Then
                    resourceTypesSourceField = New ObservableCollection(Of ResourceType)(CreateResources())
                End If

                Return resourceTypesSourceField
            End Get
        End Property

        Private Function CreateResources() As List(Of ResourceType)
            Dim resourcesProgrammes As IEnumerable(Of IResource)
            Dim resourcesTVs As IEnumerable(Of IResource)
            Dim resourceTypes As List(Of ResourceType)

            resourcesProgrammes = New List(Of IResource) From {
    New Resource("Movies", "Programme"),
    New Resource("Sports", "Programme"),
    New Resource("Shows", "Programme"),
    New Resource("Kids", "Programme")
}

            resourcesTVs = New List(Of IResource) From {
    New Resource("LiveCastNews", "TV"),
    New Resource("Voozy", "TV"),
    New Resource("Sportix", "TV")
}
            resourceTypes = New List(Of ResourceType)()

            Dim resourceTypeProgramme As ResourceType = New ResourceType("Programme")
            resourceTypeProgramme.Resources.AddRange(resourcesProgrammes)
            Dim resourceTypeTV As ResourceType = New ResourceType("TV")
            resourceTypeTV.Resources.AddRange(resourcesTVs)

            resourceTypes.Add(resourceTypeProgramme)
            resourceTypes.Add(resourceTypeTV)

            Return resourceTypes
        End Function
        ' << radscheduleview-populating-with-data-data-binding-support-overview-block_3-vb

        ' >> radscheduleview-populating-with-data-data-binding-support-overview-block_5-vb
        Private categoriesField As ObservableCollection(Of Category)
        Public ReadOnly Property Categories As ObservableCollection(Of Category)
            Get
                If categoriesField Is Nothing Then
                    categoriesField = CreateCategories()
                End If

                Return categoriesField
            End Get
        End Property

        Private Function CreateCategories() As ObservableCollection(Of Category)
            Dim categories As ObservableCollection(Of Category) = New ObservableCollection(Of Category)() From {
                New Category("Red Category", New SolidColorBrush(Colors.Red)),
                New Category("Orange Category", New SolidColorBrush(Colors.Orange)),
                New Category("Green Category", New SolidColorBrush(Colors.Green))
            }

            Return categories
        End Function
        ' << radscheduleview-populating-with-data-data-binding-support-overview-block_5-vb

        ' >> radscheduleview-populating-with-data-data-binding-support-overview-block_7-vb
        Private timeMarkersField As ObservableCollection(Of TimeMarker)
        Public ReadOnly Property TimeMarkers As ObservableCollection(Of TimeMarker)
            Get
                If timeMarkersField Is Nothing Then
                    timeMarkersField = CreateTimeMarkers()
                End If

                Return timeMarkersField
            End Get
        End Property

        Private Function CreateTimeMarkers() As ObservableCollection(Of TimeMarker)
            Dim timeMarkers As ObservableCollection(Of TimeMarker) = New ObservableCollection(Of TimeMarker)() From {
            New TimeMarker("Busy", New SolidColorBrush(Colors.Red)),
            New TimeMarker("Free", New SolidColorBrush(Colors.Green))
            }

            Return timeMarkers
        End Function
        ' << radscheduleview-populating-with-data-data-binding-support-overview-block_7-vb

        ' >> radscheduleview-populating-with-data-data-binding-support-overview-block_9-vb
        Private groupDescriptionsField As GroupDescriptionCollection
        Public ReadOnly Property GroupDescriptions As GroupDescriptionCollection
            Get
                If groupDescriptionsField Is Nothing Then
                    groupDescriptionsField = New GroupDescriptionCollection() From {
                        New DateGroupDescription()
                    }
                    Dim groupDescription As TimeZoneGroupDescription = New TimeZoneGroupDescription()
                    groupDescriptionsField.Add(groupDescription)
                End If
                Return groupDescriptionsField
            End Get
        End Property
        ' << radscheduleview-populating-with-data-data-binding-support-overview-block_9-vb

    End Class
End Namespace
