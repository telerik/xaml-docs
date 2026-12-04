Imports System.Windows
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class

    ' >> radpropertygrid-features-filtering-block_2-vb
    Public Class MyPropertyDefinition
        Inherits PropertyDefinition
        Public Overrides ReadOnly Property IsFiltered As Boolean
            Get
                If Not String.IsNullOrEmpty(SearchString) Then
                    Return Value.ToString().Contains(SearchString) OrElse DisplayName.Contains(SearchString)
                Else
                    Return True
                End If
            End Get
        End Property
    End Class
    ' << radpropertygrid-features-filtering-block_2-vb
End Namespace
