Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Persistence
Imports Telerik.Windows.Persistence.SerializationMetadata

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class FeaturesPersistenceFrameworkDefiningProperties
        Inherits Window
        Private radButton As RadButton
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-features-persistence-framework-defining-properties-block_7-xaml
            Dim propertyNameMetadata = CType(PersistenceManager.GetSerializationOptions(radButton)(0), PropertyNameMetadata)
            Dim widthPropertyInfo = GetType(RadButton).GetProperty("Width")
            Dim result = propertyNameMetadata.ShouldSerialize(widthPropertyInfo, "Width")
            ' << radpersistenceframework-features-persistence-framework-defining-properties-block_7-xaml
        End Sub

    End Class
End Namespace
