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

namespace smallInventory.Products.Batches
{
    public partial class UpdateBatchInfoScreen : Form
    {

        public event Action OnSave; 

         enum enUpdateMode
        {
            SalePriceAndNotes=1,
            DisposalStock=2,
        }
        enUpdateMode _Mode;
        int _BatchId = -1;
        decimal? _SalePrice = 0;
        int _DisposalStock = 0;
        string _Notes;
        BatchesService _BatchesService=new BatchesService();
        public UpdateBatchInfoScreen(int batchId,decimal?salePrice,string notes)
        {
            InitializeComponent();
            _BatchId = batchId;
            _Mode=enUpdateMode.SalePriceAndNotes;
            _SalePrice=salePrice;
            _Notes=notes;


        }
        public UpdateBatchInfoScreen(int batchId)
        {
            InitializeComponent();
            _BatchId = batchId;
            _Mode=enUpdateMode.DisposalStock;
      


        }
        void setMode()
        {
            if (_Mode==enUpdateMode.SalePriceAndNotes)
            {
                lblDispose.Visible=txtDisposal.Visible=false;
                txtSale.Text=_SalePrice==null?"Null":_SalePrice.ToString();
                txtNotes.Text=_Notes;

            }
            else
            {
                lblNotes.Visible=txtNotes.Visible=lblSale.Visible=txtSale.Visible=false;
            }
        }
        private void UpdateBatchInfoScreen_Load(object sender, EventArgs e)
        {
            if(_BatchId==-1)this.Close();
            setMode();
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_Mode==enUpdateMode.SalePriceAndNotes)
                {
                    if (await _BatchesService.UpdateSalePriceAndNotes(new BatchUpdateSalePriceAndNotesDTO(_BatchId,Convert.ToDecimal(txtSale.Text),ClsGlobal.CurrentUser.UserId,txtNotes.Text),ClsGlobal.CurrentUser.Permissions))
                    {
                        MessageBox.Show("Success");
                    }
                    else throw new Exception("Failed");
                }
                else {

                    if (await _BatchesService.DisposalStock(new BatchUpdateQuantityDTO(_BatchId, Convert.ToDecimal(txtDisposal.Text), ClsGlobal.CurrentUser.UserId,DateTime.Now), ClsGlobal.CurrentUser.Permissions))
                    {
                        MessageBox.Show("Success");
                    }
                    else throw new Exception("Failed");
                }
                OnSave?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
