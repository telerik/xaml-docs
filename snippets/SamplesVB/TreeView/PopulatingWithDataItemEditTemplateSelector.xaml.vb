Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataItemEditTemplateSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
    ' >> radtreeview-populating-with-data-item-edit-template-selector-block_6-vb
    Public Class LeagueDataTemplateSelector
        Inherits DataTemplateSelector
        Public Property LeagueTemplate As DataTemplate
        Public Property DivisionTemplate As DataTemplate
        Public Property TeamTemplate As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is League Then
                Return LeagueTemplate
            ElseIf TypeOf item Is Division Then
                Return DivisionTemplate
            Else
                Return TeamTemplate
            End If

        End Function
    End Class
    ' << radtreeview-populating-with-data-item-edit-template-selector-block_6-vb
    ' >> radtreeview-populating-with-data-item-edit-template-selector-block_9-vb
    Public Class LeagueItemEditTemplateSelector
        Inherits DataTemplateSelector
        Private leagueTemplateField As DataTemplate
        Private divisionTemplateField As DataTemplate
        Private teamTemplateField As DataTemplate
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
        Public Property LeagueTemplate As DataTemplate
            Get
                Return leagueTemplateField
            End Get
            Set(value As DataTemplate)
                leagueTemplateField = value
            End Set
        End Property
        Public Property DivisionTemplate As DataTemplate
            Get
                Return divisionTemplateField
            End Get
            Set(value As DataTemplate)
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
    End Class
    ' << radtreeview-populating-with-data-item-edit-template-selector-block_9-vb
End Namespace
