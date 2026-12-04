using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesRadenumeditor : Window
    {
        public FeaturesRadenumeditor()
        {
            this.InitializeComponent();
        }



        // >> radpropertygrid-features-radenumeditor-block_2-cs
        [Flags]
        public enum PermissionsAllNone
        {
            All = -1,
            None = 0,
            Read = 1,
            Write = 2,
            Execute = 4
        }
        // << radpropertygrid-features-radenumeditor-block_2-cs

        private static class RadEnumEditorPermissionsExample
        {
            // >> radpropertygrid-features-radenumeditor-block_4-cs
            [Flags]
            public enum Permissions
            {
                All = -1,
                None = 0,
                [Display(Name = "Reading")]
                Read = 1,
                [Description("Writing")]
                Write = 2,
                [Display(Name = "Executing")]
                [Description("Exe")]
                Execute = 4
            }
            // << radpropertygrid-features-radenumeditor-block_4-cs
        }

    }
    // >> radpropertygrid-features-radenumeditor-block_1-cs
    [Flags]
    public enum Permissions
    {
        Read = 1,
        Write = 2,
        Execute = 4
    }
    // << radpropertygrid-features-radenumeditor-block_1-cs
}