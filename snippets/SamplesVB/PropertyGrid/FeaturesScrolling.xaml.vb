Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesScrolling
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpropertygrid-features-scrolling-block_3-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim propertyDefinition = Me.PropertyGrid1.PropertyDefinitions.Where(Function(x) Equals(x.DisplayName, "IsMarried")).FirstOrDefault()
            If propertyDefinition IsNot Nothing Then
                Me.PropertyGrid1.ScrollIntoViewAsync(propertyDefinition, New Action(Of PropertyGridField)(Sub(f) f.IsSelected = True))
            End If
        End Sub
        ' << radpropertygrid-features-scrolling-block_3-vb

    End Class
End Namespace
