Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System.Collections.Generic
Imports System.Windows.Data
Imports System

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesDefiningPropertysets
        Inherits Window
        Private RadPropertyGrid As RadPropertyGrid
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpropertygrid-features-defining-propertysets-block_3-vb
            RadPropertyGrid.PropertySet("FillColor") = Colors.Blue
            ' << radpropertygrid-features-defining-propertysets-block_3-vb

            ' >> radpropertygrid-features-defining-propertysets-block_4-vb
            RadPropertyGrid.UpdatePropertySetValue("FillColor", Colors.Blue, False)
            ' << radpropertygrid-features-defining-propertysets-block_4-vb
        End Sub




        ' >> radpropertygrid-features-defining-propertysets-block_6-vb
        Private Sub RadPropertyGrid_AutoGeneratingPropertyDefinition(sender As Object, e As Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs)
            If Equals(e.PropertyDefinition.DisplayName, "CornersCount") Then
                e.PropertyDefinition.EditorTemplate = TryCast(Me.LayoutRoot.Resources("editorTemplate"), DataTemplate)
            End If
        End Sub
        ' << radpropertygrid-features-defining-propertysets-block_6-vb



    End Class
    ' >> radpropertygrid-features-defining-propertysets-block_7-vb
    Public Class MyConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return Integer.Parse(value.ToString())
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
    End Class
    ' << radpropertygrid-features-defining-propertysets-block_7-vb
    ' >> radpropertygrid-features-defining-propertysets-block_1-vb
    Public Class Ellipse
        Public Property FillColor As Color
        Public Property RadiusX1 As Double
        Public Property RadiusX2 As Double
        Public Property Center As Point
    End Class

    Public Class RegularPolygon
        Public Property CornersCount As Integer
        Public Property FillColor As Color
        Public Property Center As Point
        Public Property SideLength As Double
    End Class

    Public Class ViewModel
        Public ReadOnly Property Shapes As IEnumerable(Of Object)
            Get
                Return New List(Of Object)() From {
                        New Ellipse() With {
        .Center = New Point(1, 1),
        .FillColor = Colors.Red,
        .RadiusX1 = 4,
        .RadiusX2 = 2
        },
                            New RegularPolygon() With {
        .Center = New Point(3, 2),
        .FillColor = Colors.Blue,
        .CornersCount = 3,
        .SideLength = 10
    }
}
            End Get
        End Property
    End Class
    ' << radpropertygrid-features-defining-propertysets-block_1-vb
End Namespace
