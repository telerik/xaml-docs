' Shared helper base class for documentation code snippets.
' Some documentation articles show a single combined snippet that both declares an
' "Application.Resources" style block AND demonstrates usage of that style in a Grid,
' as one inline code block. Since "Application.Resources" explicit property-element
' syntax requires its immediate parent to actually be (or derive from) Application,
' and System.Windows.Application has no content property for arbitrary UI elements,
' this class derives from Application and exposes a Content property so both parts
' of such combined snippets can compile unchanged as siblings under this root.
Imports System.Windows
Imports System.Windows.Markup

Namespace WpfApplication.SamplesCS.Common
    <ContentProperty("Content")>
    Public Class ThemesHost
        Inherits Application
        Public Property Content As Object
    End Class
End Namespace
