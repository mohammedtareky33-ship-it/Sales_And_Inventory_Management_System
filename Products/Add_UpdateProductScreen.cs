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
    
    public partial class Add_UpdateProductScreen : Form
    {
        enMode _Mode;
        ProductsService _productsService=new ProductsService();
        ProductReadDTO _productRead;
        ProductAddDTO _productAdd;
        ProductUpdateDTO _productUpdate;
        public Add_UpdateProductScreen()
        {
            InitializeComponent();
            _Mode=enMode.Add;

        }
        public Add_UpdateProductScreen(ProductReadDTO product)
        {
            InitializeComponent();
            _Mode=enMode.Update;
            _productRead=product;

        }
        void setAddMode()
        {
            lblProductId.Text="ProductId=???";
            lblTitle.Text="Add Mode";
        }
        void setUpdateMode()
        {
            if(_productRead==null)
                this.Close();
            lblProductId.Text="ProductId="+_productRead.ProductId;
            lblTitle.Text="Update Mode";
            txtProductName.Text=_productRead.ProductName;
            txtProductName.Enabled=false;

        }

        void setMode()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    setAddMode();
                break;
                    case enMode.Update:
                    setUpdateMode();
                    break;
            }
            
            }

        private void TextBox2_TextChanged(object sender, EventArgs e)
        {


        }

        private void Add_UpdateProductScreen_Load(object sender, EventArgs e)
        {
            setMode();

        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (_Mode==enMode.Add)
            {
                try
                { _productAdd=new ProductAddDTO(txtProductName.Text.Trim(), ClsGlobal.CurrentUser.UserId, txtNotes.Text);
                    int ProductId = await _productsService.Add(_productAdd, ClsGlobal.CurrentUser.Permissions);
                    if (ProductId>0)
                    {
                        MessageBox.Show("Adding process was successed");
                        _productRead=new ProductReadDTO(ProductId, _productAdd.ProductName,_productAdd.Notes);
                    }
                    else
                    {
                        throw new Exception("Adding proccess was failed");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                
                _Mode = enMode.Update;
                setMode();
            }
            else if (_Mode==enMode.Update) {
                try
                {
                    if(await _productsService.Update(new ProductUpdateDTO(_productRead.ProductId,txtNotes.Text), ClsGlobal.CurrentUser.Permissions))
                    {
                        MessageBox.Show("Updating process was successed");
                  
                    }
                    else
                    {
                        throw new Exception("Updating proccess was failed");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
        }
    }
}
