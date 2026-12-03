Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Data
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class StylesAndTemplatesTemplatingGroupheaders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radscheduleview-styles-and-templates-templating-groupheaders-block_4-vb
    Public Class EmployeeResource
        Inherits Resource
        Public Property Photo As String
        Public Property Brush As Brush
    End Class
    ' << radscheduleview-styles-and-templates-templating-groupheaders-block_4-vb

    ' >> radscheduleview-styles-and-templates-templating-groupheaders-block_6-vb
    Public Class CustomGroupHeaderContentTemplateSelector
        Inherits ScheduleViewDataTemplateSelector
        Public Property HorizontalTemplate As DataTemplate
        Public Property VerticalTemplate As DataTemplate
        Public Property HorizontalResourceTemplate As DataTemplate
        Public Property VerticalResourceTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject, activeViewDeifinition As ViewDefinitionBase) As DataTemplate
            Dim cvg As CollectionViewGroup = TryCast(item, CollectionViewGroup)
            If cvg IsNot Nothing AndAlso TypeOf cvg.Name Is IResource Then
                If activeViewDeifinition.GetOrientation() = Orientation.Vertical Then
                    If HorizontalResourceTemplate IsNot Nothing Then
                        Return HorizontalResourceTemplate
                    End If
                Else
                    If VerticalResourceTemplate IsNot Nothing Then
                        Return VerticalResourceTemplate
                    End If
                End If
            End If

            If cvg IsNot Nothing AndAlso TypeOf cvg.Name Is Date Then
                If activeViewDeifinition.GetOrientation() = Orientation.Vertical Then
                    Return HorizontalTemplate
                Else
                    Return VerticalTemplate
                End If
            End If
            Return MyBase.SelectTemplate(item, container, activeViewDeifinition)
        End Function
    End Class
    ' << radscheduleview-styles-and-templates-templating-groupheaders-block_6-vb
End Namespace
