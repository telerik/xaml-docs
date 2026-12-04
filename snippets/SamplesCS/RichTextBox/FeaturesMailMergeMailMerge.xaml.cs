using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMailMergeMailMerge : Window
    {
        public FeaturesMailMergeMailMerge()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        public class Employee
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string JobTitle { get; set; }
        }

        // >> radrichtextbox-features-mail-merge-mail-merge-block_1-cs
        public class ExamplesDataContext
        {
            private List<Employee> employees = new List<Employee>()
        {
            new Employee()
            {
                FirstName = "Andrew",
                LastName = "Fuller",
                JobTitle = "Director - Finance",
            },
            new Employee()
            {
                FirstName = "Nancy",
                LastName = "Davolio",
                JobTitle = "Director - Human Resources",
            },
            new Employee()
            {
                FirstName = "Robert",
                LastName = "King",
                JobTitle = "Engineering Design Manager",
            },
            new Employee()
            {
                FirstName = "Margaret",
                LastName = "Peacock",
                JobTitle = "Finance & Investments Officer",
            }
        };

            public List<Employee> Employees
            {
                get { return employees; }
            }
        }
        // << radrichtextbox-features-mail-merge-mail-merge-block_1-cs

        private void ConfigureAndPreviewMailMerge()
        {
            // >> radrichtextbox-features-mail-merge-mail-merge-block_2-cs
            this.radRichTextBox.Document.MailMergeDataSource.ItemsSource = new ExamplesDataContext().Employees;
            // << radrichtextbox-features-mail-merge-mail-merge-block_2-cs

            // >> radrichtextbox-features-mail-merge-mail-merge-block_3-cs
            MergeField field = new MergeField() { PropertyPath = "FirstName" };
            // << radrichtextbox-features-mail-merge-mail-merge-block_3-cs

            // >> radrichtextbox-features-mail-merge-mail-merge-block_4-cs
            field.DisplayMode = FieldDisplayMode.Result;
            this.radRichTextBox.ChangeFieldDisplayMode(field.FieldStart, FieldDisplayMode.Result);
            this.radRichTextBox.ChangeAllFieldsDisplayMode(FieldDisplayMode.Result);
            // << radrichtextbox-features-mail-merge-mail-merge-block_4-cs

            // >> radrichtextbox-features-mail-merge-mail-merge-block_5-cs
            this.radRichTextBox.InsertField(field);
            this.radRichTextBox.InsertField(field, FieldDisplayMode.DisplayName);
            // << radrichtextbox-features-mail-merge-mail-merge-block_5-cs

            // >> radrichtextbox-features-mail-merge-mail-merge-block_6-cs
            this.radRichTextBox.PreviewFirstMailMergeDataRecord();

            this.radRichTextBox.PreviewLastMailMergeDataRecord();

            this.radRichTextBox.PreviewMailMergeDataRecordAtIndex(0);

            this.radRichTextBox.PreviewNextMailMergeDataRecord();

            this.radRichTextBox.PreviewPreviousMailMergeDataRecord();
            // << radrichtextbox-features-mail-merge-mail-merge-block_6-cs
        }

        private void MergeRecords(int index)
        {
            // >> radrichtextbox-features-mail-merge-mail-merge-block_7-cs
            this.radRichTextBox.MailMergeCurrentRecord(); // returns a RadDocument that is the result of substituting the merge fields with the data from the current record. The current record can be specified through the MailMergeSource API:</para>

            this.radRichTextBox.Document.MailMergeDataSource.MoveToFirst();

            this.radRichTextBox.Document.MailMergeDataSource.MoveToLast();

            this.radRichTextBox.Document.MailMergeDataSource.MoveToNext();

            this.radRichTextBox.Document.MailMergeDataSource.MoveToPrevious();

            this.radRichTextBox.Document.MailMergeDataSource.MoveToIndex(index);

            this.radRichTextBox.MailMerge(false); // returns a RadDocument that is the result of Mail Merging all records. The parameter specifies if a page break should be inserted between the records (default value is true).
                                                  // << radrichtextbox-features-mail-merge-mail-merge-block_7-cs
        }

    }
}