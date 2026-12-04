Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataItemContainerStyleSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



    End Class
    ' >> radtreeview-populating-with-data-item-container-style-selector-block_8-vb
    Public Class LeagueItemContainerStyleSelector
        Inherits StyleSelector
        Private leagueStyleField As Style
        Private divisionStyleField As Style
        Private teamStyleField As Style
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is League Then
                Return leagueStyleField
            ElseIf TypeOf item Is Division Then
                Return divisionStyleField
            ElseIf TypeOf item Is Team Then
                Return teamStyleField
            End If
            Return Nothing
        End Function
        Public Property LeagueStyle As Style
            Get
                Return leagueStyleField
            End Get
            Set(value As Style)
                leagueStyleField = value
            End Set
        End Property
        Public Property DivisionStyle As Style
            Get
                Return divisionStyleField
            End Get
            Set(value As Style)
                divisionStyleField = value
            End Set
        End Property
        Public Property TeamStyle As Style
            Get
                Return teamStyleField
            End Get
            Set(value As Style)
                teamStyleField = value
            End Set
        End Property
    End Class
    ' << radtreeview-populating-with-data-item-container-style-selector-block_8-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataItemContainerStyleSelectorBlock5

    ' >> radtreeview-populating-with-data-item-container-style-selector-block_6-vb
    Public Class LeagueItemContainerStyleSelector
        Inherits StyleSelector
    End Class
    ' << radtreeview-populating-with-data-item-container-style-selector-block_6-vb
End Namespace
