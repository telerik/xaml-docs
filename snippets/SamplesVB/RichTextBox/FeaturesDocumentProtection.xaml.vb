Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesDocumentProtection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureUsers()
            ' >> radrichtextbox-features-document-protection-block_1-vb
            radRichTextBox.Users = New PermissionInfoCollection() From {
    PermissionInfo.CreateEveryonePermissionInfo(),
                        New PermissionInfo("jmiller", PermissionType.Individual, "James Miller"),
                        New PermissionInfo("jsmith", PermissionType.Individual, "John Smith"),
                        New PermissionInfo("rbrown", PermissionType.Individual, "Robert Brown"),
                        New PermissionInfo("Administrators", PermissionType.Group, "Administrators")
                    }
            ' << radrichtextbox-features-document-protection-block_1-vb

            ' >> radrichtextbox-features-document-protection-block_2-vb
            radRichTextBox.CurrentUser = New UserInfo("Users", "James Miller", "jmiller", "jmiller@example.com")
            ' << radrichtextbox-features-document-protection-block_2-vb

            ' >> radrichtextbox-features-document-protection-block_3-vb
            Dim CurrentUsers As List(Of UserInfo) = New List(Of UserInfo)() From {
    New UserInfo("Users", "James Miller", "jmiller", "jmiller@example.com"),
    New UserInfo("Administrators", "John Smith", "jsmith", "jsmith@example.com"),
    New UserInfo("Administrators", "Robert Brown", "rbrown", "rbrown@example.com")
}
            ' << radrichtextbox-features-document-protection-block_3-vb

            Dim dataContext = New With {CurrentUsers
            }
            ' >> radrichtextbox-features-document-protection-block_5-vb
            Me.comboBoxLoggedUser.ItemsSource = dataContext.CurrentUsers
            Me.comboBoxLoggedUser.SelectedIndex = 0
            ' << radrichtextbox-features-document-protection-block_5-vb
        End Sub

        ' >> radrichtextbox-features-document-protection-block_6-vb
        Private Sub comboBoxLoggedUser_SelectionChanged(sender As Object, e As Controls.SelectionChangedEventArgs)
            radRichTextBox.CurrentUser = TryCast(Me.comboBoxLoggedUser.SelectedItem, UserInfo)
        End Sub
        ' << radrichtextbox-features-document-protection-block_6-vb

        Private Sub ProtectDocument()
            ' >> radrichtextbox-features-document-protection-block_8-vb
            radRichTextBox.Document.ProtectDocument(DocumentProtectionMode.ReadOnly, "password")
            ' << radrichtextbox-features-document-protection-block_8-vb
        End Sub

        Private Sub UnprotectDocument()
            ' >> radrichtextbox-features-document-protection-block_9-vb
            radRichTextBox.Document.UnprotectDocument("password")
            ' << radrichtextbox-features-document-protection-block_9-vb
        End Sub

        Private Sub InsertPermissionRange()
            ' >> radrichtextbox-features-document-protection-block_10-vb
            Dim info As PermissionRangeInfo = New PermissionRangeInfo()
            info.Type = PermissionType.Individual
            info.Name = radRichTextBox.CurrentUser.Username
            Dim infos As List(Of PermissionRangeInfo) = New List(Of PermissionRangeInfo)() From {
                info
            }
            radRichTextBox.InsertPermissionRange(infos)
            ' << radrichtextbox-features-document-protection-block_10-vb
        End Sub

    End Class
End Namespace
