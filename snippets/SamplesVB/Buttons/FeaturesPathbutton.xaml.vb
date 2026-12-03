Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesPathbutton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Public Sub Example1()
            ' >> radbuttons-features-pathbutton-example_2_defining_a_button_in_code-vb
            Dim pathButton As RadPathButton = New RadPathButton() With {
                .PathGeometry = New EllipseGeometry() With {
                    .RadiusX = 10,
                    .RadiusY = 10
                }
            }
            ' << radbuttons-features-pathbutton-example_2_defining_a_button_in_code-vb
        End Sub

        Public Sub Example2()
            ' >> radbuttons-features-pathbutton-example_3_setting_the_path_geometry_in_code-vb
            Dim pathButton As RadPathButton = New RadPathButton() With {
                .PathGeometry = GeometryParser.GetGeometry("M3,7L9,7L9,4L13,8L9,12L9,9L3,9z")
            }
            ' << radbuttons-features-pathbutton-example_3_setting_the_path_geometry_in_code-vb
        End Sub

        Public Sub Example3()
            ' >> radbuttons-features-pathbutton-example_5_setting_the_content_position_in_code-vb
            Dim pathButton As RadPathButton = New RadPathButton() With {
                .Content = "Path button",
                .ContentPlacement = Dock.Right
            }
            ' << radbuttons-features-pathbutton-example_5_setting_the_content_position_in_code-vb
        End Sub




    End Class
End Namespace
