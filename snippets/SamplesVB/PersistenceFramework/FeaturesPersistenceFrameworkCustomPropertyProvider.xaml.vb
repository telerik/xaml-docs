Imports System.Windows
Imports Telerik.Windows.Persistence.Services
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.PersistenceFramework
    Public Partial Class FeaturesPersistenceFrameworkCustomPropertyProvider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_1-vb
            'ServiceProvider.RegisterPersistenceProvider<ICustomPropertyProvider>(System.Type type, Telerik.Windows.Persistence.Services.IPersistenceProvider provider);
            ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_1-vb
            ' >> radpersistenceframework-features-persistence-framework-custom-property-provider-block_3-vb
            Call ServiceProvider.RegisterPersistenceProvider(Of ICustomPropertyProvider)(GetType(SampleControl), New SampleCustomPropertyProvider())
            ' << radpersistenceframework-features-persistence-framework-custom-property-provider-block_3-vb
        End Sub

        Public Class SampleControl
            Inherits Control
        End Class

        Public Class SampleCustomPropertyProvider
            Implements IPersistenceProvider
        End Class

    End Class


End Namespace
