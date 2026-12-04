Imports System.Windows
Imports System
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesRadenumeditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radpropertygrid-features-radenumeditor-block_2-vb
        <Flags>
        Public Enum PermissionsAllNone
            All = -1
            None = 0
            Read = 1
            Write = 2
            Execute = 4
        End Enum
        ' << radpropertygrid-features-radenumeditor-block_2-vb

        Private NotInheritable Class RadEnumEditorPermissionsExample
            ' >> radpropertygrid-features-radenumeditor-block_4-vb
            <Flags>
            Public Enum Permissions
                All = -1
                None = 0
                <Display(Name:="Reading")>
                Read = 1
                <Description("Writing")>
                Write = 2
                <Display(Name:="Executing")>
                <Description("Exe")>
                Execute = 4
            End Enum
            ' << radpropertygrid-features-radenumeditor-block_4-vb
        End Class

    End Class
    ' >> radpropertygrid-features-radenumeditor-block_1-vb
    <Flags>
    Public Enum Permissions
        Read = 1
        Write = 2
        Execute = 4
    End Enum
    ' << radpropertygrid-features-radenumeditor-block_1-vb
End Namespace
