using BuisnessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using static smallInventory.ClsGlobal;
using static System.Convert;
namespace smallInventory.Products.Batches
{
    public partial class AllBatchesForProductScreen : Form
    {
        
        ProductReadDTO _productRead;
        BatchesService _batchesService=new BatchesService();
        int _batchesCount = 0;
        int _PageSize = 2;
        (List<BatchReadDTO> batches, int count) _allBatches = (new List<BatchReadDTO>(), 0);

        public AllBatchesForProductScreen(ProductReadDTO product,int pageSize)
        {
            InitializeComponent();
            _productRead = product;
            _PageSize = pageSize;
        }
        async Task LoadData(int pageNum)
        {
            if (cbFilters.SelectedIndex == 0)
                _allBatches=await _batchesService.getAllBatchesOfProduct(_productRead.ProductId, pageNum, _PageSize, CurrentUser.Permissions);
            else if (cbFilters.SelectedIndex == 1)
            {
               _allBatches = (new List<BatchReadDTO>(), 1);
                var batch = await _batchesService.getBatchForBatchAndProductId(ToInt32(textBox1.Text),_productRead.ProductId ,CurrentUser.Permissions);
                _allBatches.batches.Add(batch);
           
            }
        }
        void loadPagesOnCbPageNum()
        {
            cbPageNum.Items.Clear();
            int pagesNum =(int) Math.Ceiling((decimal)_batchesCount/_PageSize);
            for (int i = 1; i <=pagesNum; i++)
            {
                cbPageNum.Items.Add(i);
            }
        }
        void LoadDataDataGridView1()
        {
            dataGridView1.Rows.Clear();
            var batches=_allBatches.batches;
            foreach (var batch in batches)
            {
                dataGridView1.Rows.Add(batch.BatchId,batch.PurchasePrice,batch.SalePrice,batch.Quantity,batch.CreatedByUserName,batch.UpdatedByUserName,batch.AddDateTime,batch.LastUpdateDateTime,batch.IsActive);
            }
        }
        void CbPageNum_SelectedIndexChangedWithOutEvent(int index)
        {
            cbPageNum.SelectedIndexChanged-=CbPageNum_SelectedIndexChanged;
            cbPageNum.SelectedIndex = index;
            cbPageNum.SelectedIndexChanged+=CbPageNum_SelectedIndexChanged;
        }
        private void AllBatchesForProductScreen_Load(object sender, EventArgs e)
        {
            
            cbFilters.SelectedIndex=0;
            if (_productRead==null||_PageSize==0)
                this.Close();
            lblProductId.Text=_productRead.ProductId.ToString();
            lblProductName.Text=_productRead.ProductName;
            textBox1.KeyPress+= UI_Utilies.OnlyIntOnTextBox;
            cbPageNum.Items.Add(1);
            cbPageNum.SelectedIndex = 0;
         
        }
     
        async Task LoadDataAndSetIt(int pageNum)
        {

            await LoadData(pageNum);
            if (_allBatches.count!=_batchesCount)
            {
                _batchesCount= _allBatches.count;
                loadPagesOnCbPageNum();
                CbPageNum_SelectedIndexChangedWithOutEvent(pageNum-1);
            }
            LoadDataDataGridView1();
        }
        private async void CbPageNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pageNum = cbPageNum.SelectedIndex+1;
            await LoadDataAndSetIt(pageNum);
         
        }

        private void UpdateSalePriceAndNotesToolStripMenuItem_Click(object sender, EventArgs e)
        {
     
            UpdateBatchInfoScreen updateBatchInfoScreen = new UpdateBatchInfoScreen(ToInt32(dataGridView1.CurrentRow.Cells[0].Value), ToDecimal(dataGridView1.CurrentRow.Cells[2].Value), _allBatches.batches[dataGridView1.CurrentRow.Index].Notes);
            updateBatchInfoScreen.OnSave+=async () => await LoadDataAndSetIt(1);
            updateBatchInfoScreen.ShowDialog();
        }

        private void DisposeStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateBatchInfoScreen updateBatchInfoScreen = new UpdateBatchInfoScreen(ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
            updateBatchInfoScreen.OnSave+=async () => await LoadDataAndSetIt(1);
            updateBatchInfoScreen.ShowDialog();
        }

        private async void ActivateDeactivateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isActive = ToBoolean(dataGridView1.CurrentRow.Cells[8].Value);
            int batchId = ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            int currentPage=cbPageNum.SelectedIndex+1;
            try
            {
                if (!isActive)
                {
                    await _batchesService.ActivateBatchAndDeactivateOtherForProduct(batchId, CurrentUser.Permissions);
                }
                else
                {
                    await _batchesService.DeactivateBatch(batchId, CurrentUser.Permissions);
                }
              await  LoadDataAndSetIt(1);//because data returned in Active then Last Update Date 
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            
        }

        private async void CbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedIndex == 0)
            { await LoadDataAndSetIt(1);
              textBox1.Visible = false;
            button1.Visible = false;
            }
            else
            {
                textBox1.Visible=true;
                button1.Visible=true;
            }
         
                
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
            await LoadDataAndSetIt(1);
        }

        private void ShowAllStockMovementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int batchId=(int)dataGridView1.CurrentRow?.Cells[0].Value;
            AllStockMovementsOfBatchScreencs allStockMovementsOfBatchScreen=new AllStockMovementsOfBatchScreencs(batchId);
            allStockMovementsOfBatchScreen.ShowDialog();
        }


     
    }
}
