Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.Timeline
Imports System
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesCustomizingItems
        Inherits Window
        Private radTimeline1Field As RadTimeline
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtimeline-features-customizing-items-block_3-vb
            Dim dataSource As List(Of Item) = New List(Of Item)()
            Dim startDate = New DateTime(2011, 1, 1)
            Dim endDate = New DateTime(2011, 6, 1)

            Dim r As Random = New Random()
            Dim i = startDate

            While i < endDate
                dataSource.Add(New Item() With {
                    .[Date] = i,
                    .Duration = TimeSpan.FromDays(r.Next(50, 100))
                })
                i = i.AddMonths(1)
            End While

            For index = 0 To 14
                dataSource.Add(New Item() With {
                    .[Date] = startDate.AddMonths(r.Next(0, 5)).AddDays(15)
                })
            Next
            radTimeline1Field.ItemsSource = dataSource

        End Sub
        Public Class Item
            Public Property Duration As TimeSpan
            Public Property [Date] As Date
        End Class
        ' << radtimeline-features-customizing-items-block_3-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline3
    Public Class Product
        Public Property Duration As TimeSpan
        Public Property [Date] As Date
    End Class

    Public Class ExampleViewModel
        Inherits ViewModelBase
        Public Property CustomItemTemplateSelector As DataTemplateSelector
    End Class




    ' >> radtimeline-features-customizing-items-block_5-vb
    Public Class CustomItemTemplateSelector
        Inherits DataTemplateSelector
        Public Property InstantItemTemplate As DataTemplate
        Public Property ItemWithDurationTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim data As TimelineDataItem = TryCast(item, TimelineDataItem)
            Dim productItem As Product

            If data Is Nothing Then
                productItem = TryCast(item, Product)
            Else
                productItem = TryCast(data.DataItem, Product)
            End If

            If productItem Is Nothing Then Return MyBase.SelectTemplate(item, container)

            If productItem.Duration.Days <> 0 Then
                Return ItemWithDurationTemplate
            Else
                Return InstantItemTemplate
            End If
        End Function
    End Class
    ' << radtimeline-features-customizing-items-block_5-vb
End Namespace

Namespace WpfApplication.SamplesCS.Timeline2
    Public Partial Class FeaturesCustomizingItems
        ' >> radtimeline-features-customizing-items-block_7-vb
        Private customItemTemplateSelectorField As DataTemplateSelector
        Public Property CustomItemTemplateSelector As DataTemplateSelector
            Get
                Return customItemTemplateSelectorField
            End Get
            Set(value As DataTemplateSelector)
                customItemTemplateSelectorField = value
            End Set
        End Property
        ' << radtimeline-features-customizing-items-block_7-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline3


End Namespace
