using System;
using System.Globalization;
using System.Windows.Data;
using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

namespace WpfApplication.SamplesCS.TreeView
{






    public class NorthwindDataSource
    {
        internal static void BeginLoadingProducts(Categories category)
        {
            throw new NotImplementedException();
        }

        internal void BeginLoadingProducts(PopulatingWithDataDatabindingToWcfServiceModel.Categories category)
        {
            throw new NotImplementedException();
        }
    }





    public class ServiceFacade
    {
        public static ServiceFacade Instance { get; } = new ServiceFacade();

        public object Drives { get; set; }
    }

    public class File
    {
    }

    public class Directory
    {
    }

    public class Drive
    {
    }









}
