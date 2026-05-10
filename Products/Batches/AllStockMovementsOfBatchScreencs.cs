using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuisnessLayer;
using System.Windows.Forms;
using SharedLayer;
using static smallInventory.ClsGlobal;
using static SharedLayer.InvoiceTypes;
using static SharedLayer.ResonsOfStockMovementsClass;
using static System.Convert;
namespace smallInventory.Products.Batches
{
    public partial class AllStockMovementsOfBatchScreencs : Form
    {
        int _BatchId = -1;
        int _PageSize = 4;
        (List<StockMovementReadDTO> movements, int count) _AllMovements = (new List<StockMovementReadDTO>(),0);
        int _movementsCount = 0;
        class MovementsFilter
        {
            public List<byte> TypeIds = new List<byte>();
            public int? UserId { get; set; } = null;
            public(DateTime from,DateTime to)? TimeInterval { get; set; }=null;

        
        }
        MovementsFilter _Filter=new MovementsFilter();
        BatchesService _batchService=new BatchesService();
        public AllStockMovementsOfBatchScreencs(int batchId)
        {
            InitializeComponent();
            _BatchId=batchId;
        }
        async Task LoadData(int pageNum)
        {
            _AllMovements=  await _batchService.getAllMovementsForBatchIdFiltered(_BatchId, _Filter.UserId, _Filter.TypeIds, _Filter.TimeInterval, pageNum, _PageSize, CurrentUser.Permissions);
        }
        void LoadDataOn_dataGridView()
        {
            dataGridView1.Rows.Clear();
            var Movements = _AllMovements.movements;
            if (Movements == null) return;
            foreach (var move in Movements)
            {

                dataGridView1.Rows.Add(ReasonMovementsMap[(enReasonOfMovement)move.Reason],move.PurchasePrice,move.Quantity,move.PurchasePrice*move.Quantity,move.DateTimeMove,move.CreatedByUserName,move.IsIn);
            }
        }
        async Task loadDataAndSetIt(int pageNum)
        {
            await LoadData(pageNum);
            if (_AllMovements.count!=_movementsCount)
            {
                _movementsCount=_AllMovements.count;
                loadPagesOn_cbPageNum();
                LoadDataOn_dataGridView();
                CbPageNum_SelectedIndexChangedWithOutEvent(pageNum-1);
            }
            LoadDataOn_dataGridView();
        }
        void loadPagesOn_cbPageNum()
        {
            cbPageNum.Items.Clear();
            int pagesNum = (int)Math.Ceiling((decimal)_movementsCount/_PageSize);
            cbPageNum.Items.Add(1);
            for (int i = 2; i <=pagesNum; i++)
            {
                cbPageNum.Items.Add(i);
            }
        }

        void CbPageNum_SelectedIndexChangedWithOutEvent(int index)
        {
            cbPageNum.SelectedIndexChanged-=CbPageNum_SelectedIndexChanged;
            cbPageNum.SelectedIndex = index;
            cbPageNum.SelectedIndexChanged+=CbPageNum_SelectedIndexChanged;

        }
        private void AllStockMovementsOfBatchScreencs_Load(object sender, EventArgs e)
        {
            cbPageNum.SelectedIndex = 0;
            txtUserId.KeyPress+=UI_Utilies.OnlyIntOnTextBox;
            setTagsForMoveTypeFilters();
            set_dtpFromAnd_dtpToConfig();
        }
        void set_dtpFromAnd_dtpToConfig()
        {
            DateTime Now = DateTime.Now;
            dtpFrom.Format=dtpTo.Format=DateTimePickerFormat.Custom;
            dtpTo.CustomFormat=dtpFrom.CustomFormat="yyyy/MM/dd hh:mm:ss";
            dtpFrom.MaxDate =Now.Subtract(new TimeSpan(0, 5, 0));
            dtpFrom.MinDate = new DateTime(2020, 1, 1);
            dtpTo.MinDate=dtpFrom.Value.AddMinutes(5);
            dtpTo.MaxDate = Now;
        }
        private void CbEnabledTypesFilter_CheckedChanged(object sender, EventArgs e)
        {
            gbMovementTypes.Enabled=cbEnabledTypesFilter.Checked;  
        }

        private void CbEnableUserFilter_CheckedChanged(object sender, EventArgs e)
        {
            gbUserIdFilter.Enabled = cbEnableUserFilter.Checked;
        }
        void setTagsForMoveTypeFilters()
        {
            cbSale.Tag=(byte)enReasonOfMovement.Sale;
            cbPurchase.Tag=(byte)enReasonOfMovement.Purchase;
            cbReturnPurchase.Tag=(byte)enReasonOfMovement.ReturnPurchase;
            cbReturnSale.Tag=(byte)enReasonOfMovement.ReturnSale;
            cbDisposal.Tag=(byte)enReasonOfMovement.DisposalStock;
        }

        private void CbEnabledDateTimeFilter_CheckedChanged(object sender, EventArgs e)
        {
            gbDateTimeFilter.Enabled=cbEnabledDateTimeFilter.Checked;
        }
        void setFilter()
        {
            _Filter=new MovementsFilter();
            if (gbMovementTypes.Enabled)
            {
                var ctrls = gbMovementTypes.Controls;
                foreach (var ctrl in ctrls)
                {
                    if (ctrl is CheckBox)
                    {
                        var current = (CheckBox)ctrl;
                        if (current.Checked)
                            _Filter.TypeIds.Add((byte)current.Tag);
                    }
                }
            }

            if (gbDateTimeFilter.Enabled)
            {
                _Filter.TimeInterval=(dtpFrom.Value, dtpTo.Value);
            }
            if (gbUserIdFilter.Enabled)
            {
                _Filter.UserId=ToInt32(txtUserId.Text);
            }
        }

        private async void CbPageNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int currentPage=cbPageNum.SelectedIndex+1;
           
          
            await loadDataAndSetIt(currentPage);
        }

        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            setFilter();
            await loadDataAndSetIt(1);
        }

        private void DtpFrom_ValueChanged(object sender, EventArgs e)
        {

            dtpTo.MinDate=dtpFrom.Value.AddMinutes(5);

            dtpTo.MaxDate=DateTime.Now;
        }

        private void DtpTo_ValueChanged(object sender, EventArgs e)
        {
            dtpTo.MaxDate=DateTime.Now;

            dtpFrom.MaxDate= dtpTo.Value.Subtract(new TimeSpan(0, 5, 0));

        }
    }
}
