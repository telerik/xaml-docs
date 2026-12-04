Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsConfiguration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private dayDefintion As DayViewDefinition = New DayViewDefinition()
        Private weekDefinition As WeekViewDefinition = New WeekViewDefinition()
        Private monthDefinition As MonthViewDefinition = New MonthViewDefinition()
        Private monthDefintion As MonthViewDefinition = New MonthViewDefinition()
        Private timelineDefinition As TimelineViewDefinition = New TimelineViewDefinition()

        Private Sub ConfigureViewDefinitions()
            ' >> radscheduleview-features-viewdefinitions-configuration-block_2-vb
            dayDefintion.LargeChangeInterval = New DateTimeInterval(2, 0)
            monthDefinition.LargeChangeInterval = New DateTimeInterval(4, 2)
            ' << radscheduleview-features-viewdefinitions-configuration-block_2-vb

            ' >> radscheduleview-features-viewdefinitions-configuration-block_4-vb
            monthDefintion.SmallChangeInterval = New DateTimeInterval(11, 0)
            timelineDefinition.SmallChangeInterval = New DateTimeInterval(3, 0)
            ' << radscheduleview-features-viewdefinitions-configuration-block_4-vb

            ' >> radscheduleview-features-viewdefinitions-configuration-block_6-vb
            dayDefintion.DayStartTime = New TimeSpan(7, 30, 00)
            weekDefinition.DayStartTime = New TimeSpan(8, 0, 0)
            timelineDefinition.DayStartTime = New TimeSpan(11, 30, 0)
            ' << radscheduleview-features-viewdefinitions-configuration-block_6-vb

            ' >> radscheduleview-features-viewdefinitions-configuration-block_8-vb
            dayDefintion.DayEndTime = New TimeSpan(17, 30, 00)
            weekDefinition.DayEndTime = New TimeSpan(18, 0, 0)
            timelineDefinition.DayEndTime = New TimeSpan(21, 30, 0)
            ' << radscheduleview-features-viewdefinitions-configuration-block_8-vb

            ' >> radscheduleview-features-viewdefinitions-configuration-block_10-vb
            dayDefintion.VisibleDays = 4
            weekDefinition.VisibleDays = 11
            monthDefintion.VisibleDays = 21
            timelineDefinition.VisibleDays = 9
            ' << radscheduleview-features-viewdefinitions-configuration-block_10-vb

            ' >> radscheduleview-features-viewdefinitions-configuration-block_13-vb
            dayDefintion.Orientation = Orientation.Horizontal
            weekDefinition.Orientation = Orientation.Horizontal
            timelineDefinition.Orientation = Orientation.Vertical
            ' << radscheduleview-features-viewdefinitions-configuration-block_13-vb
        End Sub

        ' >> radscheduleview-features-viewdefinitions-configuration-block_14-vb
        Public Class MyViewModel
            Inherits ExampleViewModel(Of Appointment)
            Private groupFilterField As Func(Of Object, Boolean)

            Public Sub New()
                groupFilterField = New Func(Of Object, Boolean)(AddressOf GroupFilterFunc)
            End Sub

            Public Property GroupFilter As Func(Of Object, Boolean)
                Get
                    Return groupFilterField
                End Get
                Private Set(value As Func(Of Object, Boolean))
                    If groupFilterField IsNot value Then
                        groupFilterField = value
                        OnPropertyChanged(Function() GroupFilter)
                    End If
                End Set
            End Property

            Private Function GroupFilterFunc(groupName As Object) As Boolean
                If TypeOf groupName Is Date Then
                    Return CDate(groupName).DayOfWeek = DayOfWeek.Saturday OrElse CDate(groupName).DayOfWeek = DayOfWeek.Sunday
                End If
                Return True
            End Function
        End Class
        ' << radscheduleview-features-viewdefinitions-configuration-block_14-vb

        Friend Class Wrapper31231
            ' >> radscheduleview-features-viewdefinitions-configuration-block_16-vb
            Public Class MyViewModel
                Inherits ExampleViewModel(Of Appointment)
                Private subGroupsFilterField As Func(Of IGroupInfo, Boolean)

                Public Sub New()
                    subGroupsFilterField = New Func(Of IGroupInfo, Boolean)(AddressOf FilterSpeakersByRooms)
                End Sub

                Public Property SubGroupsFilter As Func(Of IGroupInfo, Boolean)
                    Get
                        Return subGroupsFilterField
                    End Get
                    Private Set(value As Func(Of IGroupInfo, Boolean))
                        subGroupsFilterField = value
                        OnPropertyChanged(Function() SubGroupsFilter)
                    End Set
                End Property

                Private Function FilterSpeakersByRooms(groupInfo As IGroupInfo) As Boolean
                    If groupInfo IsNot Nothing Then
                        Dim currentResource = TryCast(groupInfo.Name, Resource)

                        Dim parentResource = TryCast(groupInfo.ParentGroupInfo.Name, Resource)

                        If currentResource IsNot Nothing AndAlso parentResource IsNot Nothing Then
                            ' John Steel has only Expert level subjects.
                            If Equals(currentResource.ResourceType, "Speaker") Then
                                If Equals(currentResource.ResourceName, "John Steel") AndAlso Not Equals(parentResource.ResourceName, "Expert") Then
                                    Return False
                                End If

                                ' Howard Snyder has only Basic and Advanced level subjects.
                                If Equals(currentResource.ResourceName, "Howard Snyder") AndAlso Equals(parentResource.ResourceName, "Expert") Then
                                    Return False
                                End If

                                ' Martine Rance has only Basic level subjects.
                                If Equals(currentResource.ResourceName, "Martine Rance") AndAlso Not Equals(parentResource.ResourceName, "Basic") Then
                                    Return False
                                End If

                                ' Daniel Tonini has only Advanced level subjects.
                                If Equals(currentResource.ResourceName, "Daniel Tonini") AndAlso Not Equals(parentResource.ResourceName, "Advanced") Then
                                    Return False
                                End If
                            End If
                        End If

                        Dim [date] As Date
                        ' Hide the Advanced subgroup for the days that have no advanced subjects.
                        If Date.TryParse(groupInfo.ParentGroupInfo.Name.ToString(), [date]) Then
                            If Equals(currentResource.ResourceName, "Basic") AndAlso ([date].DayOfWeek >= DayOfWeek.Friday OrElse [date].DayOfWeek = DayOfWeek.Sunday) Then
                                Return False
                            End If
                        End If
                    End If

                    Return True
                End Function
            End Class
            ' << radscheduleview-features-viewdefinitions-configuration-block_16-vb
        End Class

        Public Class ExampleViewModel(Of T)
            Inherits ViewModelBase

        End Class
    End Class
End Namespace
