using SharedLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory
{
    public static class UI_Utilies
    {
      public class InvoiceItemViewModel
        {
         public   InvoiceItemAddDTO Item { get; }
            public string ProductName { get; }
            public InvoiceItemViewModel(InvoiceItemAddDTO item, string productName)
            {
                Item = item;
                ProductName = productName;
            }

        }
    public  static void OnlyIntOnTextBox(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    public    static void OnlyNumbersOnTextBox(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar)&&e.KeyChar!='.')
            {
                e.Handled = true;
            }
        }
    }

}
