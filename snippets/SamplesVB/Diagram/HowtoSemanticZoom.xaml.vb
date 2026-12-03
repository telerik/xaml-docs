Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoSemanticZoom
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-semantic-zoom-block_1-vb
        Public Class CustomNode
            Inherits HierarchicalNodeViewModel
            Private currentDisplayModeField As ItemDisplayMode
            Public Property CurrentDisplayMode As ItemDisplayMode
                Get
                    Return currentDisplayModeField
                End Get
                Friend Set(value As ItemDisplayMode)
                    If currentDisplayModeField <> value Then
                        currentDisplayModeField = value
                        MyBase.OnPropertyChanged("CurrentDisplayMode")
                    End If
                End Set
            End Property

            Public Property Email As String

            Public Property Phone As String

            Public Property ImagePath As String

            Public Property Address As String

            Public Property HeadCount As Integer

            Public Property JobPosition As String

            Public Property FirstName As String

            Public Property LastName As String

            Public Sub New()
                CurrentDisplayMode = ItemDisplayMode.Small
            End Sub
        End Class

        Public Enum ItemDisplayMode
            Medium
            Large
            Small
        End Enum
        ' << raddiagram-howto-semantic-zoom-block_1-vb

        ' >> raddiagram-howto-semantic-zoom-block_2-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Public Property Employees As ObservableGraphSourceBase(Of CustomNode, LinkViewModelBase(Of CustomNode))

            Public Sub New()
                Employees = New ObservableGraphSourceBase(Of CustomNode, LinkViewModelBase(Of CustomNode))()
                Employees.AddNode(New CustomNode() With {
    .FirstName = "Andrew",
    .LastName = "Fuller",
    .Email = "afuller@contoso.com",
    .Phone = "(205) 555 - 9898",
    .Address = "London, 120 Hanover Sq.",
    .Position = New Point(250, 250),
    .ImagePath = "/Images/AndrewFuller.jpg",
    .JobPosition = "CEO"
})
            End Sub
        End Class
        ' << raddiagram-howto-semantic-zoom-block_2-vb

        ' >> raddiagram-howto-semantic-zoom-block_5-vb
        Public Property ItemsCurrentDisplayMode As ItemDisplayMode
        ' << raddiagram-howto-semantic-zoom-block_5-vb
        Friend Class WrapperClass2323

            ' >> raddiagram-howto-semantic-zoom-block_6-vb
            Public Class MainViewModel
                Inherits ViewModelBase
                Private Shared SmallToNormalTemplateThreshHold As Double = 1.2R
                Private Shared NormallToLargeTemplateThreshHold As Double = 2.1R

                Public Property Employees As ObservableGraphSourceBase(Of CustomNode, LinkViewModelBase(Of CustomNode))

                Private zoomFactorField As Double
                ''' <summary>
                '''     Gets or sets the zoom factor of the diagram.
                ''' </summary>
                Public Property ZoomFactor As Double
                    Get
                        Return zoomFactorField
                    End Get
                    Friend Set(value As Double)
                        If zoomFactorField <> value Then
                            zoomFactorField = value
                            OnZoomChanged()
                            MyBase.OnPropertyChanged("ZoomFactor")
                        End If
                    End Set
                End Property
                Public Property ItemsCurrentDisplayMode As ItemDisplayMode

                Public Sub New()
                    Employees = New ObservableGraphSourceBase(Of CustomNode, LinkViewModelBase(Of CustomNode))()
                    Employees.AddNode(New CustomNode() With {
    .FirstName = "Andrew",
    .LastName = "Fuller",
    .Email = "afuller@contoso.com",
    .Phone = "(205) 555 - 9898",
    .Address = "London, 120 Hanover Sq.",
    .Position = New Point(250, 250),
    .ImagePath = "/Images/AndrewFuller.jpg",
    .JobPosition = "CEO"
})
                    ItemsCurrentDisplayMode = ItemDisplayMode.Medium
                    ZoomFactor = 1
                End Sub

                Private Sub OnZoomChanged()
                    Dim newMode As ItemDisplayMode
                    If SmallToNormalTemplateThreshHold < ZoomFactor AndAlso ZoomFactor <= NormallToLargeTemplateThreshHold Then
                        newMode = ItemDisplayMode.Medium
                    ElseIf ZoomFactor <= SmallToNormalTemplateThreshHold Then
                        newMode = ItemDisplayMode.Small
                    Else
                        newMode = ItemDisplayMode.Large
                    End If

                    If ItemsCurrentDisplayMode <> newMode Then ChangeAllShapesDisplayMode(newMode)
                End Sub

                Private Sub ChangeAllShapesDisplayMode(newMode As ItemDisplayMode)
                    ItemsCurrentDisplayMode = newMode
                    For Each node In Employees.InternalItems
                        node.CurrentDisplayMode = newMode
                    Next
                End Sub
            End Class
            ' << raddiagram-howto-semantic-zoom-block_6-vb
        End Class
    End Class
End Namespace
