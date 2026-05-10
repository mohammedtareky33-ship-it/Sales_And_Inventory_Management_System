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
using static SharedLayer.InvoiceTypes;
using static System.Convert;
using static smallInventory.ClsGlobal;
using System.Runtime.CompilerServices;

namespace smallInventory.Invoices
{
    public partial class ShowAllInvoicesScreen : Form
    {
        (List<InvoiceReadDTO> invoices,int count) _AllInvoices=(new List<InvoiceReadDTO>(),0);
        int _PageSize=4;
        int _InvoicesCount = 0;
        InvoiceService _InvoiceService=new InvoiceService();
        public ShowAllInvoicesScreen()
        {
            InitializeComponent();
        }
        class InvoicesSearchFilterModel
        {
       
            public List<byte> invoiceTypeIds { get; set; } = new List<byte>();
            public (int? prevId, bool isNullInFilter) PrevInvoiceId { get; set; } = (null, false);
            public int? UserId { get; set; } = null;
              public (DateTime from, DateTime to)? TimeInterval { get; set; }=null;
        }
        InvoicesSearchFilterModel _InvoiceFilters = new InvoicesSearchFilterModel();
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
        void setTagsForInvoiceTypeFilters()
        {
            cbSale.Tag=(byte)enInvoiceType.Sale;
            cbPurchase.Tag=(byte)enInvoiceType.Purchase;
            cbReturnPurchase.Tag=(byte)enInvoiceType.ReturnPurchase;
            cbReturnSale.Tag=(byte)enInvoiceType.ReturnSale;
            cbExpenses.Tag=(byte)enInvoiceType.Expenses;
        }
   
        

        private void CbEnabledTypesFilter_CheckedChanged(object sender, EventArgs e)
        {
 
            
                gbInvoiceTypes.Enabled = cbEnabledTypesFilter.Checked;
      
            

        }

        private void CbEnableUserFilter_CheckedChanged(object sender, EventArgs e)
        {
            gbUserIdFilter.Enabled = cbEnableUserFilter.Checked;
            cbEnabledByInvoiceId.Checked = false;
        }

        private void CbEnablePrevFilter_CheckedChanged(object sender, EventArgs e)
        {
            gbPrevFilter.Enabled=rbNonePrevInvoice.Checked = cbEnablePrevFilter.Checked;
            cbEnabledByInvoiceId.Checked = false;

        }

        private void ByDateTime_CheckedChanged(object sender, EventArgs e)
        {
            gbDateTimeFilter.Enabled=cbEnabledDateTimeFilter.Checked;
            cbEnabledByInvoiceId.Checked= false;
        }
        void setTextBoxesKeyPressConstrains()
        {
            txtInvoiceId.KeyPress+=UI_Utilies.OnlyIntOnTextBox;
            txtPrevInvoiceId.KeyPress+=UI_Utilies.OnlyIntOnTextBox;
            txtUserId.KeyPress+=UI_Utilies.OnlyIntOnTextBox;
        }
        private async void ShowAllInvoicesScreen_Load(object sender, EventArgs e)
        {
            cbPageNum.SelectedIndex=0;
            setTagsForInvoiceTypeFilters();
            set_dtpFromAnd_dtpToConfig();
            setTextBoxesKeyPressConstrains();
           await loadDataAndSetIt(1);
        }
        void loadPagesOn_cbPageNum()
        {
            cbPageNum.Items.Clear();
            int pagesNum = (int)Math.Ceiling((decimal)_InvoicesCount/_PageSize);
            cbPageNum.Items.Add(1);
            for (int i = 2; i <=pagesNum; i++)
            {
                cbPageNum.Items.Add(i);
            }
        }
        void LoadDataOn_dataGridView()
        {
            dataGridView1.Rows.Clear();
            var invoices = _AllInvoices.invoices;
            if (invoices == null)  return;
            foreach (var invoice in invoices) {

                dataGridView1.Rows.Add(invoice.InvoiceId, TypesMap[(enInvoiceType)invoice.TypeId],invoice.TotalPurchasePrice,invoice.TotalSalePrice,invoice.InvoiceDateTime,invoice.PrevInvoiceId,invoice.CreatedByUserName);
            }
        }
        async Task LoadData(int pageNum,int invoiceId=-1)
        {
            if(invoiceId<0)
            _AllInvoices=await _InvoiceService.getAllInvoicesWithFilters(_InvoiceFilters.invoiceTypeIds,_InvoiceFilters.PrevInvoiceId,_InvoiceFilters.UserId,_InvoiceFilters.TimeInterval,pageNum,_PageSize);
            else
            {
                _AllInvoices.invoices.Clear();
                _AllInvoices.invoices.Add(await _InvoiceService.getInvoiceWithDetails(invoiceId, CurrentUser.Permissions));
                _AllInvoices.count = 1;
            }
        }

        private void CbEnabledByInvoiceId_CheckedChanged(object sender, EventArgs e)
        {
    
            if (cbEnabledByInvoiceId.Checked)
            {
                var controls = gbCheckFilters.Controls;
                foreach (var ctrl in controls)
                {
                    if (ctrl is CheckBox )
                    { var currentBox = (CheckBox)ctrl;
                        if(currentBox!=cbEnabledByInvoiceId)
                        currentBox.Checked=false;

                    }
                }
                cbEnabledByInvoiceId.Checked = true;
            }
        
            gbInvoiceIdFilter.Enabled = cbEnabledByInvoiceId.Checked;

        }
     




        private void RbNonePrevInvoice_CheckedChanged(object sender, EventArgs e)
        {
            if(rbNonePrevInvoice.Checked)
                txtPrevInvoiceId.Enabled=false;
            else txtPrevInvoiceId.Enabled=true;
        }
        async Task loadDataAndSetIt(int pageNum, int invoiceId= -1)
        {
            await LoadData(pageNum, invoiceId);
            if (_AllInvoices.count!=_InvoicesCount)
            {
                _InvoicesCount=_AllInvoices.count;
                loadPagesOn_cbPageNum();
                LoadDataOn_dataGridView();
                CbPageNum_SelectedIndexChangedWithOutEvent(pageNum-1);
            }
            LoadDataOn_dataGridView();
        }
        //void On_gbInvoiceTypesCheckBoxesChanged(object sender,EventArgs e)
        //{
        //    var currentCb=(CheckBox)sender;
            
        //    if(currentCb.Checked)
            
        //        _InvoiceFilters.invoiceTypeIds.Add((byte)currentCb.Tag);
            
        //    else
        //        _InvoiceFilters.invoiceTypeIds.Remove((byte)currentCb.Tag);
        //}
        //void setOnCheckedChangedEventsForgbInvoiceTypesCheckBoxes()
        //{
        //    var controls = gbInvoiceTypes.Controls;
        //    foreach (var ctrl in controls)
        //    {
        //        if (ctrl is CheckBox && (CheckBox)ctrl!=cbEnabledByInvoiceId)
        //        {
        //            var currentBox = (CheckBox)ctrl;
        //            currentBox.CheckedChanged+=On_gbInvoiceTypesCheckBoxesChanged;

        //        }
        //    }
        //}
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            _InvoiceFilters=new InvoicesSearchFilterModel();
            if (gbInvoiceIdFilter.Enabled)
            {
                await loadDataAndSetIt(1, ToInt32(txtInvoiceId.Text));
          
                return;
            }
            if (gbInvoiceTypes.Enabled)
            {
                var ctrls = gbInvoiceTypes.Controls;
                foreach (var ctrl in ctrls)
                {
                    if(ctrl is CheckBox)
                    {
                        var current=(CheckBox)ctrl;
                        if(current.Checked)
                        _InvoiceFilters.invoiceTypeIds.Add((byte)current.Tag);
                    }
                }
            }
            if (gbPrevFilter.Enabled)
            {
                if (rbNonePrevInvoice.Checked)
                    _InvoiceFilters.PrevInvoiceId=(null, true);
                else
                    _InvoiceFilters.PrevInvoiceId=(ToInt32(txtPrevInvoiceId.Text), true);

            }
            if (gbDateTimeFilter.Enabled)
            {
                _InvoiceFilters.TimeInterval=(dtpFrom.Value, dtpTo.Value);
            }
            if (gbUserIdFilter.Enabled)
            {
                _InvoiceFilters.UserId=ToInt32(txtUserId.Text);
            }

            await loadDataAndSetIt(1);
      



        }
     void   CbPageNum_SelectedIndexChangedWithOutEvent(int index)
        {
            cbPageNum.SelectedIndexChanged-=CbPageNum_SelectedIndexChanged;
            cbPageNum.SelectedIndex = index;
            cbPageNum.SelectedIndexChanged+=CbPageNum_SelectedIndexChanged;

        }
        private async void CbPageNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int currentPage=cbPageNum.SelectedIndex+1;


            await loadDataAndSetIt(currentPage);

        }

        private async void ShowAllInvoiceInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index=dataGridView1.CurrentRow.Index;
            var currentInvoice = _AllInvoices.invoices[index];
            if (currentInvoice.Items.Count==0&&currentInvoice.TypeId!=(byte)enInvoiceType.Expenses)
            {
                currentInvoice.Items.AddRange(await _InvoiceService.getInvoiceItems(currentInvoice.InvoiceId));
            }
            InvoiceInfoScreen invoiceInfoScreen=new InvoiceInfoScreen(currentInvoice);
            invoiceInfoScreen.ShowDialog();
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

        private void GbFilters_Enter(object sender, EventArgs e)
        {

        }
    }
}
