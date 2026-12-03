using Telerik.Windows.Controls;

namespace ProjectNamespace
{
    // >> radwindow-features-radwindowinterophelper-block_4-cs
    public partial class CustomWindow : RadWindow
    {
        public CustomWindow()
        {
            InitializeComponent();
        }

        protected override bool ShouldShowInTaskSwitcher()
        {
            return false;
        }
    }
    // << radwindow-features-radwindowinterophelper-block_4-cs
}
