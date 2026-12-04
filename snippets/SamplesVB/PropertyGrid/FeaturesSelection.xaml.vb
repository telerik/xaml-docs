Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpropertygrid-features-selection-block_2-vb
            Me.propertyGrid.SelectionMode = Controls.SelectionMode.Multiple
            ' << radpropertygrid-features-selection-block_2-vb
        End Sub


        ' >> radpropertygrid-features-selection-block_4-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Private selectedDefinitionField As Object

            Public Property SelectedDefinition As Object
                Get
                    Return selectedDefinitionField
                End Get
                Set(value As Object)
                    If value IsNot selectedDefinitionField Then
                        selectedDefinitionField = value
                        OnPropertyChanged("SelectedDefinition")
                    End If
                End Set
            End Property
        End Class
        ' << radpropertygrid-features-selection-block_4-vb

        ' >> radpropertygrid-features-selection-block_6-vb
        Private Sub propertyGrid_SelectionChanged(sender As Object, e As SelectionChangeEventArgs)
            Dim propertyDefinition = TryCast(e.AddedItems(0), PropertyDefinition)
            MessageBox.Show($"You selected property definition with DisplayName: {propertyDefinition.DisplayName}")
        End Sub
        ' << radpropertygrid-features-selection-block_6-vb

    End Class
End Namespace
