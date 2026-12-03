Imports System.Windows
Imports System.Windows.Controls
Imports System.IO
Imports System
Imports Telerik.Windows.Documents.Proofing

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class FeaturesMultilanguageSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radspellchecker-features-multilanguage-support-block_1-vb
            'Here we take the IControlSpellChecker instance for the TextBox Control
            Dim controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(GetType(TextBox))
            'We get the SpellChecker property and cast it to DocumentSpellChecker (which inherits from ISpellChecker) 
            Dim documentSpellChecker = CType(controlSpellchecker.SpellChecker, DocumentSpellChecker)
            'Then we set the SpellCheckingCulture of DocumentSpellChecker to Spanish
            documentSpellChecker.SpellCheckingCulture = New CultureInfo("es-ES")
            ' << radspellchecker-features-multilanguage-support-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radspellchecker-features-multilanguage-support-block_2-vb
            'Here we take the IControlSpellChecker instance for the TextBoxControl
            Dim controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(GetType(TextBox))
            'We get the SpellChecker property and cast it to DocumentSpellChecker(which inherits from ISpellChecker) 
            Dim documentSpellChecker = CType(controlSpellchecker.SpellChecker, DocumentSpellChecker)
            'Then we add the class deriving from RadDictionary and the Culture info to the DocumentSpellChecker(we are using Spanish again for the example)
            documentSpellChecker.AddDictionary(New RadEs_ESDictionary(), New CultureInfo("es-ES"))
            ' << radspellchecker-features-multilanguage-support-block_2-vb
        End Sub

        ' >> radspellchecker-features-multilanguage-support-block_3-vb
        Public Class RadEs_ESDictionary
            Inherits RadDictionary
            Public Sub New()
            End Sub
            Protected Overrides Sub EnsureDictionaryLoadedOverride()
                Dim stream As Stream = Application.GetResourceStream(New Uri("SpellCheckingInSpanishRRTB;component/es-ES.tdf", UriKind.Relative)).Stream
                Load(stream)
            End Sub
        End Class
        ' << radspellchecker-features-multilanguage-support-block_3-vb

    End Class
End Namespace
