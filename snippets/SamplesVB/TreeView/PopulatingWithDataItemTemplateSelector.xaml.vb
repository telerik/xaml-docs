Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataItemTemplateSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
    Friend Class WrapperClass6
        Public Class LeagueDataTemplateSelector
            Inherits DataTemplateSelector
            ' >> radtreeview-populating-with-data-item-template-selector-block_4-vb
            Private leagueTemplateField As HierarchicalDataTemplate
            Private divisionTemplateField As HierarchicalDataTemplate
            Private teamTemplateField As DataTemplate
            Public Sub New()
            End Sub
            Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
                If TypeOf item Is League Then
                    Return leagueTemplateField
                ElseIf TypeOf item Is Division Then
                    Return divisionTemplateField
                ElseIf TypeOf item Is Team Then
                    Return teamTemplateField
                End If
                Return Nothing
            End Function
            Public Property LeagueTemplate As HierarchicalDataTemplate
                Get
                    Return leagueTemplateField
                End Get
                Set(value As HierarchicalDataTemplate)
                    leagueTemplateField = value
                End Set
            End Property
            Public Property DivisionTemplate As HierarchicalDataTemplate
                Get
                    Return divisionTemplateField
                End Get
                Set(value As HierarchicalDataTemplate)
                    divisionTemplateField = value
                End Set
            End Property
            Public Property TeamTemplate As DataTemplate
                Get
                    Return teamTemplateField
                End Get
                Set(value As DataTemplate)
                    teamTemplateField = value
                End Set
            End Property
            ' << radtreeview-populating-with-data-item-template-selector-block_4-vb
        End Class
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataItemTemplateSelectorBlock1

    ' >> radtreeview-populating-with-data-item-template-selector-block_2-vb
    Public Class LeagueDataTemplateSelector
        Inherits DataTemplateSelector
    End Class
    ' << radtreeview-populating-with-data-item-template-selector-block_2-vb
End Namespace
