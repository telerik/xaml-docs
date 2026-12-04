Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Automation.Peers
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class Performance
        Inherits Window
        Private largeCollectionOfPropertyDefinitions As ObservableCollection(Of Object)
        Private propertyGrid As RadPropertyGrid
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-performance-block_3-vb
            propertyGrid.PropertyDefinitions.SuspendNotifications()
            For Each propertyDefinition As PropertyDefinition In largeCollectionOfPropertyDefinitions
                propertyGrid.PropertyDefinitions.Add(propertyDefinition)
            Next
            propertyGrid.PropertyDefinitions.ResumeNotifications()
            ' << radpropertygrid-performance-block_3-vb
        End Sub

        Friend Class App
            ' >> radpropertygrid-performance-block_1-vb
            Public Sub New()
                AutomationManager.AutomationMode = AutomationMode.Disabled
                InitializeComponent()
            End Sub
            ' << radpropertygrid-performance-block_1-vb
            Private Sub InitializeComponent()

            End Sub
        End Class
        Friend Class Wrapper
            Friend Class App
                ' >> radpropertygrid-performance-block_2-vb
                Public Sub New()
                    Telerik.Windows.Input.Touch.TouchManager.IsEnabled = False
                    InitializeComponent()
                End Sub
                ' << radpropertygrid-performance-block_2-vb
                Public Sub InitializeComponent()
                End Sub
            End Class
        End Class
    End Class
End Namespace
