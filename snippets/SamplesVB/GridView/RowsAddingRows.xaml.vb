Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowsAddingRows
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-rows-adding-rows-create_custom_localizationmanager_class-vb
        Friend Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "GridViewAlwaysVisibleNewRow"
                        Return "Custom Text"
                End Select
                Return MyBase.GetStringOverride(key)

            End Function
        End Class
        ' << radgridview-rows-adding-rows-create_custom_localizationmanager_class-vb
        Public Class MainWindow
            ' >> radgridview-rows-adding-rows-apply_the_custom_localizationmanager_for_your_application-vb
            Public Sub New()
                InitializeComponent()
                LocalizationManager.Manager = New CustomLocalizationManager()
            End Sub
            ' << radgridview-rows-adding-rows-apply_the_custom_localizationmanager_for_your_application-vb

            Public Sub InitializeComponent()
            End Sub
        End Class
    End Class
End Namespace
