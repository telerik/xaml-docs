Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoUpdateResources
        Inherits Window
        Private ResourceTypes As ResourceTypeCollection
        Private locationResType As IResourceType
        Private resources As List(Of Resource) = New List(Of Resource)()

        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-howto-update-resources-block_5-vb
            locationResType.Resources.Add(New Resource("Room4"))
            ResourceTypes.Remove(locationResType)
            ResourceTypes.Add(locationResType)
            ' << radscheduleview-howto-update-resources-block_5-vb
        End Sub

        ' >> radscheduleview-howto-update-resources-block_3-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Private _showRoom1 As Boolean = True
            Private _showRoom2 As Boolean = False
            Private _showRoom3 As Boolean = True
            Private groupFilterField As Func(Of Object, Boolean)

            Public Property ShowRoom1 As Boolean
                Get
                    Return _showRoom1
                End Get
                Set(value As Boolean)
                    If _showRoom1 <> value Then
                        _showRoom1 = value
                        OnPropertyChanged(Function() ShowRoom1)
                        UpdateGroupFilter()
                    End If
                End Set
            End Property
            Public Property ShowRoom2 As Boolean
                Get
                    Return _showRoom2
                End Get
                Set(value As Boolean)
                    If _showRoom2 <> value Then
                        _showRoom2 = value
                        OnPropertyChanged(Function() ShowRoom2)
                        UpdateGroupFilter()
                    End If
                End Set
            End Property
            Public Property ShowRoom3 As Boolean
                Get
                    Return _showRoom3
                End Get
                Set(value As Boolean)
                    If _showRoom3 <> value Then
                        _showRoom3 = value
                        OnPropertyChanged(Function() ShowRoom3)
                        UpdateGroupFilter()
                    End If
                End Set
            End Property

            Public Property GroupFilter As Func(Of Object, Boolean)
                Get
                    Return groupFilterField
                End Get
                Private Set(value As Func(Of Object, Boolean))
                    groupFilterField = value
                    OnPropertyChanged(Function() GroupFilter)
                End Set
            End Property
            Private Sub UpdateGroupFilter()
            End Sub
        End Class
        ' << radscheduleview-howto-update-resources-block_3-vb
        Friend Class WrapeerClassess2323
            ' >> radscheduleview-howto-update-resources-block_4-vb
            Private Function GroupFilterFunc(groupName As Object) As Boolean
                Dim resource As IResource = TryCast(groupName, IResource)
                Return If(resource Is Nothing, True, GetEnabledGroups().Contains(resource.ResourceName, StringComparer.OrdinalIgnoreCase))
            End Function

            Private Function GetEnabledGroups() As IEnumerable(Of String)
                Dim enabledGroups As List(Of String) = New List(Of String)()

                If ShowRoom1 Then enabledGroups.Add("Room1")
                If ShowRoom2 Then enabledGroups.Add("Room2")
                If ShowRoom3 Then enabledGroups.Add("Room3")

                Return enabledGroups
            End Function

            Private Sub UpdateGroupFilter()
                GroupFilter = New Func(Of Object, Boolean)(AddressOf GroupFilterFunc)
            End Sub
            ' << radscheduleview-howto-update-resources-block_4-vb

            Public Property GroupFilter As Func(Of Object, Boolean)
            Public Property ShowRoom1 As Boolean
            Public Property ShowRoom2 As Boolean
            Public Property ShowRoom3 As Boolean
        End Class




    End Class
End Namespace
