Imports System.Windows
Imports System.Windows.Markup
Imports System.Windows.Media
Imports Telerik.Windows.Documents.FormatProviders.Xaml

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportXamlXamlVerification
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SkipValidation()
            ' >> radrichtextbox-import-export-xaml-xaml-verification-block_1-vb
            Dim provider As XamlFormatProvider = New XamlFormatProvider()

            AddHandler provider.ImportSettings.PreProcessingXaml, Sub(s, args) args.SkipXamlValidation = True
            ' << radrichtextbox-import-export-xaml-xaml-verification-block_1-vb
        End Sub

        Private Sub AllowAssemblies()
            ' >> radrichtextbox-import-export-xaml-xaml-verification-block_2-vb
            Dim provider As XamlFormatProvider = New XamlFormatProvider()
            provider.ImportSettings.AllowedAssemblies.Add("MyAssemblyName")
            provider.ImportSettings.AllowedAssemblies.Add("PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")
            provider.ImportSettings.AllowedAssemblies.Add("PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")
            ' << radrichtextbox-import-export-xaml-xaml-verification-block_2-vb
        End Sub

        Private Sub SetAssemblyToken()
            ' >> radrichtextbox-import-export-xaml-xaml-verification-block_3-vb
            Dim provider As XamlFormatProvider = New XamlFormatProvider()
            provider.ImportSettings.AllowedAssemblies.Add("PresentationFramework")
            provider.ImportSettings.AssembliesTokens("PresentationFramework") = "31bf3856ad364e35"
            ' << radrichtextbox-import-export-xaml-xaml-verification-block_3-vb
        End Sub

        Private Sub AllowTypes()
            ' >> radrichtextbox-import-export-xaml-xaml-verification-block_4-vb
            Dim provider As XamlFormatProvider = New XamlFormatProvider()
            provider.ImportSettings.AllowedTypes.Add(GetType(Controls.Label))
            provider.ImportSettings.AllowedTypes.Add(GetType(ScaleTransform))
            provider.ImportSettings.AllowedTypes.Add(GetType(NullExtension))
            ' << radrichtextbox-import-export-xaml-xaml-verification-block_4-vb
        End Sub

    End Class
End Namespace
