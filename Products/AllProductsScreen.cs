using BuisnessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smallInventory.Products
{
    public partial class AllProductsScreen : Form
    {
        ProductsService _productsService=new ProductsService();
        List<ProductReadDTO> _products;
        int _count=0;
        int newCount = 0;
        int pageSize = 10;

        public AllProductsScreen()
        {
            InitializeComponent();
        }
      async  Task  LoadData(int pageNum)
        {

            (List<ProductReadDTO>,int) result=await _productsService.getAllProducts(pageNum,pageSize,ClsGlobal.CurrentUser.Permissions);
            _products=result.Item1;
            newCount=result.Item2;
        }
        void loadDataInGridview()
        {

            if (_products == null)
                return;
            dataGridView1.Rows.Clear();
            foreach (var product in _products)
            {
                dataGridView1.Rows.Add(product.ProductId,product.ProductName,product.CreatedByUsername,product.CreatedDate);
            }

        }
        void LoadPagesOnCbPagesNum()
        {
            cbPagesNum.Items.Clear();
            int pagesCount = (int)Math.Ceiling((decimal)_count/pageSize);
            for (int i = 1; i <= pagesCount; i++)
            {
                cbPagesNum.Items.Add(i);
            }
        }
        private void AllProductsScreen_Load(object sender, EventArgs e)
        {
            cbPagesNum.Items.Add(1);
            cbPagesNum.SelectedIndex = 0;
        }
        void SelectIndexFromCbPagesNumWithoutChange(int index)
        {
            cbPagesNum.SelectedIndexChanged-=CbPagesNum_SelectedIndexChanged;
            cbPagesNum.SelectedIndex = index;
            cbPagesNum.SelectedIndexChanged+=CbPagesNum_SelectedIndexChanged;
        }
        private async void CbPagesNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int currentPage = cbPagesNum.SelectedIndex+1;
           await LoadData(currentPage);
            loadDataInGridview();
            if (newCount!=_count)
            {
                _count=newCount;

                LoadPagesOnCbPagesNum();
                SelectIndexFromCbPagesNumWithoutChange(currentPage-1);
            }

        }
    }
}
