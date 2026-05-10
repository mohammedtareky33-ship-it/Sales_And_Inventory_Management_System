using BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SharedLayer;
namespace smallInventory.NewFolder1
{
    public partial class CashFlowReport : Form
    {
        InvoiceService _invoiceService=new InvoiceService();
        CashFlowReadDTO _TotalCashFlow;
        CashFlowReadDTO _SalesCashFlow;
        public CashFlowReport()
        {
            InitializeComponent();
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void CashFlowReport_Load(object sender, EventArgs e)
        {
            DateTime Now= DateTime.Now;
            dtpFrom.Format=dtpTo.Format=DateTimePickerFormat.Custom;
            dtpTo.CustomFormat=dtpFrom.CustomFormat="yyyy/MM/dd hh:mm:ss";
            dtpFrom.MaxDate =Now.Subtract(new TimeSpan(0,5,0));
            dtpFrom.MinDate = new DateTime(2020, 1, 1);
            dtpTo.MinDate=dtpFrom.Value.Add(new TimeSpan(0,5,0));
            dtpTo.MaxDate = Now;
        }
        void loadCashFlowsInfo()
        {
            if (_TotalCashFlow!=null) {
            lblTotalCashIn.Text=_TotalCashFlow.CashIn.ToString();
            lblTotalCashOut.Text=_TotalCashFlow.CashOut.ToString();
            lblTotalProfit.Text=_TotalCashFlow.Profit.ToString();
            }
            if( _SalesCashFlow!=null)
            {
                lblSalesCashIn.Text=_SalesCashFlow.CashIn.ToString();
                lblSalesCashOut.Text=_SalesCashFlow.CashOut.ToString();
                lblSalesProfit.Text=_SalesCashFlow.Profit.ToString();
            }   
        }
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                _TotalCashFlow=await _invoiceService.getMoneyFlowBetween(dtpFrom.Value,dtpTo.Value,ClsGlobal.CurrentUser.Permissions);
                _SalesCashFlow =await _invoiceService.getSalesMoneyFlowBetween(dtpFrom.Value, dtpTo.Value, ClsGlobal.CurrentUser.Permissions);
                loadCashFlowsInfo();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DtpTo_ValueChanged(object sender, EventArgs e)
        {
            dtpFrom.MaxDate=dtpTo.Value.Subtract(new TimeSpan(0, 5, 0));
            dtpTo.MaxDate=DateTime.Now;
        }

        private void DtpFrom_ValueChanged(object sender, EventArgs e)
        {
            dtpTo.MinDate=dtpFrom.Value.AddMinutes(5);
            dtpTo.MaxDate=DateTime.Now;
                }
    }
}
