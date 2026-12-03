Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class StylesAndTemplatesGroupStyleSelectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radpropertygrid-styles-and-templates-group-style-selectors-block_1-vb
    Public Class GroupStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim groupDef As GroupDefinition = TryCast(item, GroupDefinition)
            If Equals(groupDef.DisplayName, "Group Name") Then
                Return NameGroupStyle
            ElseIf Equals(groupDef.DisplayName, "Group Phone") Then
                Return PhoneGroupStyle
            Else
                Return TitleGroupStyle
            End If
        End Function
        Public Property NameGroupStyle As Style
        Public Property PhoneGroupStyle As Style
        Public Property TitleGroupStyle As Style
    End Class
    ' << radpropertygrid-styles-and-templates-group-style-selectors-block_1-vb
End Namespace
