using System;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.ComboBox
{
    public class GetProductsCompletedEventArgs : EventArgs
    {
        public IEnumerable<Products> Result { get; set; }
    }

    public class ComboBoxWcfServiceClient
    {
        public event EventHandler<GetProductsCompletedEventArgs> GetProductsCompleted;

        public List<Products> GetProducts()
        {
            return new List<Products>();
        }

        public void GetProductsAsync()
        {
            this.GetProductsCompleted?.Invoke(this, new GetProductsCompletedEventArgs { Result = this.GetProducts() });
        }
    }
}
