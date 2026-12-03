Imports System.Windows
Imports System.Globalization
Imports System.Windows.Data
Imports System
Imports Telerik.Windows.Controls.Timeline

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class HowToHowtoExpandCollapseGroups
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimeline-how-to-howto-expand-collapse-groups-block_4-vb
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object
            If value IsNot Nothing AndAlso TypeOf value Is String Then
                Dim groupKey = CStr(value)
                Dim initiallyExpandedGroupKey = CStr(parameter)

                If Equals(groupKey, initiallyExpandedGroupKey) Then
                    Return True
                End If
            End If

            Return False
        End Function
        ' << radtimeline-how-to-howto-expand-collapse-groups-block_4-vb

        ' >> radtimeline-how-to-howto-expand-collapse-groups-block_7-vb
        Public Shared ReadOnly ExpandedGroupKeyProperty As DependencyProperty = DependencyProperty.RegisterAttached("ExpandedGroupKey", GetType(String), GetType(TimelineItemGroupControlBehavior), New PropertyMetadata(AddressOf OnExpandedGroupKeyChanged))

        Public Shared Function GetExpandedGroupKey(obj As DependencyObject) As Object
            Return CStr(obj.GetValue(ExpandedGroupKeyProperty))
        End Function

        Public Shared Sub SetExpandedGroupKey(obj As DependencyObject, value As String)
            obj.SetValue(ExpandedGroupKeyProperty, value)
        End Sub

        Private Shared Sub OnExpandedGroupKeyChanged(sender As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim timelineGroup As TimelineItemGroupControl = TryCast(sender, TimelineItemGroupControl)
            If timelineGroup Is Nothing OrElse e.NewValue Is Nothing Then Return

            timelineGroup.IsExpanded = Equals(timelineGroup.Header, CStr(e.NewValue))
        End Sub
        ' << radtimeline-how-to-howto-expand-collapse-groups-block_7-vb

    End Class

    Public Class GroupKeyToIsExpandedConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If value IsNot Nothing AndAlso TypeOf value Is String Then
                Dim groupKey = CStr(value)
                Dim initiallyExpandedGroupKey = CStr(parameter)

                If Equals(groupKey, initiallyExpandedGroupKey) Then
                    Return True
                End If
            End If

            Return False
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class

    Public Class TimelineItemGroupControlBehavior
        Public Shared ReadOnly ExpandedGroupKeyProperty As DependencyProperty = DependencyProperty.RegisterAttached("ExpandedGroupKey", GetType(String), GetType(TimelineItemGroupControlBehavior), New PropertyMetadata(AddressOf OnExpandedGroupKeyChanged))

        Public Shared Function GetExpandedGroupKey(obj As DependencyObject) As Object
            Return CStr(obj.GetValue(ExpandedGroupKeyProperty))
        End Function

        Public Shared Sub SetExpandedGroupKey(obj As DependencyObject, value As String)
            obj.SetValue(ExpandedGroupKeyProperty, value)
        End Sub

        Private Shared Sub OnExpandedGroupKeyChanged(sender As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim timelineGroup As TimelineItemGroupControl = TryCast(sender, TimelineItemGroupControl)
            If timelineGroup Is Nothing OrElse e.NewValue Is Nothing Then Return

            timelineGroup.IsExpanded = Equals(timelineGroup.Header, CStr(e.NewValue))
        End Sub
    End Class
End Namespace
