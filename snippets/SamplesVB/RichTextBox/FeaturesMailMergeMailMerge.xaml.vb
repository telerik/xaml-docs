Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMailMergeMailMerge
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property JobTitle As String
        End Class

        ' >> radrichtextbox-features-mail-merge-mail-merge-block_1-vb
        Public Class ExamplesDataContext
            Private employeesField As List(Of Employee) = New List(Of Employee)() From {
                New Employee() With {
        .FirstName = "Andrew",
        .LastName = "Fuller",
        .JobTitle = "Director - Finance"
    },
                New Employee() With {
        .FirstName = "Nancy",
        .LastName = "Davolio",
        .JobTitle = "Director - Human Resources"
    },
                New Employee() With {
        .FirstName = "Robert",
        .LastName = "King",
        .JobTitle = "Engineering Design Manager"
    },
                New Employee() With {
        .FirstName = "Margaret",
        .LastName = "Peacock",
        .JobTitle = "Finance & Investments Officer"
    }
}

            Public ReadOnly Property Employees As List(Of Employee)
                Get
                    Return employeesField
                End Get
            End Property
        End Class
        ' << radrichtextbox-features-mail-merge-mail-merge-block_1-vb

        Private Sub ConfigureAndPreviewMailMerge()
            ' >> radrichtextbox-features-mail-merge-mail-merge-block_2-vb
            radRichTextBox.Document.MailMergeDataSource.ItemsSource = New ExamplesDataContext().Employees
            ' << radrichtextbox-features-mail-merge-mail-merge-block_2-vb

            ' >> radrichtextbox-features-mail-merge-mail-merge-block_3-vb
            Dim field As MergeField = New MergeField() With {
                .PropertyPath = "FirstName"
            }
            ' << radrichtextbox-features-mail-merge-mail-merge-block_3-vb

            ' >> radrichtextbox-features-mail-merge-mail-merge-block_4-vb
            field.DisplayMode = FieldDisplayMode.Result
            radRichTextBox.ChangeFieldDisplayMode(field.FieldStart, FieldDisplayMode.Result)
            radRichTextBox.ChangeAllFieldsDisplayMode(FieldDisplayMode.Result)
            ' << radrichtextbox-features-mail-merge-mail-merge-block_4-vb

            ' >> radrichtextbox-features-mail-merge-mail-merge-block_5-vb
            radRichTextBox.InsertField(field)
            radRichTextBox.InsertField(field, FieldDisplayMode.DisplayName)
            ' << radrichtextbox-features-mail-merge-mail-merge-block_5-vb

            ' >> radrichtextbox-features-mail-merge-mail-merge-block_6-vb
            radRichTextBox.PreviewFirstMailMergeDataRecord()

            radRichTextBox.PreviewLastMailMergeDataRecord()

            radRichTextBox.PreviewMailMergeDataRecordAtIndex(0)

            radRichTextBox.PreviewNextMailMergeDataRecord()

            radRichTextBox.PreviewPreviousMailMergeDataRecord()
            ' << radrichtextbox-features-mail-merge-mail-merge-block_6-vb
        End Sub

        Private Sub MergeRecords(index As Integer)
            ' >> radrichtextbox-features-mail-merge-mail-merge-block_7-vb
            radRichTextBox.MailMergeCurrentRecord() ' returns a RadDocument that is the result of substituting the merge fields with the data from the current record. The current record can be specified through the MailMergeSource API:</para>

            radRichTextBox.Document.MailMergeDataSource.MoveToFirst()

            radRichTextBox.Document.MailMergeDataSource.MoveToLast()

            radRichTextBox.Document.MailMergeDataSource.MoveToNext()

            radRichTextBox.Document.MailMergeDataSource.MoveToPrevious()

            radRichTextBox.Document.MailMergeDataSource.MoveToIndex(index)

            radRichTextBox.MailMerge(False) ' returns a RadDocument that is the result of Mail Merging all records. The parameter specifies if a page break should be inserted between the records (default value is true).
            ' << radrichtextbox-features-mail-merge-mail-merge-block_7-vb
        End Sub

    End Class
End Namespace
