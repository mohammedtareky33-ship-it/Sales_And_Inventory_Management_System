using DataAccessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static SharedLayer.InvoiceTypes;
using static SharedLayer.ResonsOfStockMovementsClass;
namespace BuisnessLayer
{


    public class InvoiceService
    {
        BatchesService _batchesService=new BatchesService();
        InvoiceDataAccess _invoiceDataAccess=new InvoiceDataAccess();
        InvoiceItemDataAccess _invoiceItemDataAccess=new InvoiceItemDataAccess();

        void HandleDuplicateItemsInPurchaseInvoice( List<InvoiceItemAddDTO> items)
        {
            var HandledItems = items.GroupBy(n => new { n.ProductId, n.PurchasePrice }).Select(n => new InvoiceItemAddDTO(
                n.Key.ProductId, n.Key.PurchasePrice, n.Sum(x => x.Quantity)
                )).ToList();
            items.Clear();
            items.AddRange(HandledItems);
        }
        void HandleDuplicateItemsInInvoiceUnlessPurchase( List<InvoiceItemAddDTO> items)
        {
            var HandledItems = items.GroupBy(n => new { n.BatchId, n.PurchasePrice ,n.SalePrice}).Select(n => new InvoiceItemAddDTO(
               n.Key.BatchId, n.Key.PurchasePrice,n.Key.SalePrice, n.Sum(x => x.Quantity)
               )).ToList();
         
            items.Clear();
            items.AddRange(HandledItems);
        }
        bool isPurchaseInvoiceItemsValid(List<InvoiceItemAddDTO> invoiceItems)
        {


            foreach (var item in invoiceItems)
            {
       
                if (item.SalePrice!=null||item.Quantity<=0||item.ProductId<=0||item.PurchasePrice<0)
                    return false;
            }
            return true;
        }
         bool isSaleInvoiceItemsValid(List<InvoiceItemAddDTO> invoiceItems)
        {


            foreach (var item in invoiceItems)
            {

                if (item.SalePrice==null||item.Quantity<=0||item.PurchasePrice<0||item.BatchId<=0)
                    return false ;
              
            }
            return true;

        }
        bool isReturnSaleInvoiceItemsValid(List<InvoiceItemAddDTO> invoiceItems,List<InvoiceItemSimpleReadDTO> prevInvoiceItems)
        {


            foreach (var item in invoiceItems)
            {

                if (item.SalePrice!=null||item.Quantity<=0||item.PurchasePrice<0||item.BatchId<=0||!prevInvoiceItems.Exists(n => n.Quantity>=item.Quantity&&n.BatchId==item.BatchId ))
                    return false;

            }
            return true;

        }
        bool isReturnPurchaseInvoiceItemsValid(List<InvoiceItemAddDTO> invoiceItems, List<InvoiceItemReadDTO> prevInvoiceItems)
        {


            foreach (var item in invoiceItems)
            {

                if (item.SalePrice==null||item.Quantity<=0||item.PurchasePrice<0||item.BatchId<=0||!prevInvoiceItems.Exists(n => n.Quantity>=item.Quantity&&n.BatchId==item.BatchId))
                    return false;

            }
            return true;

        }


        async Task WithdrawFromBatchesForSaleInvoice(List<InvoiceItemAddDTO> invoiceItems,int currentUserId,SqlConnection con,SqlTransaction tran)
        {


            foreach (var item in invoiceItems)
            {

            ;
                BatchSimpleReadDTO batch=await _batchesService.getBatchSimpleInfo(item.BatchId,con,tran);
                if(batch==null||!batch.IsActive||item.PurchasePrice!=batch.PurchasePrice||item.SalePrice!=batch.SalePrice||item.Quantity>batch.Quantity)
                    throw new ArgumentException("some items added with invalid Batches or non avilable batches or quantity");
                if (!await _batchesService.UpdateQuantityForInvoices(new BatchUpdateQuantityDTO(item.BatchId, item.Quantity, currentUserId, DateTime.Now), enReasonOfMovement.Sale, con, tran))
                    throw new ArgumentException("some atches withdraw failed");
            }
            
        }
        async Task WithdrawFromBatchesForReturnPurchaseInvoice(List<InvoiceItemAddDTO> invoiceItems, int currentUserId, SqlConnection con, SqlTransaction tran)
        {


            foreach (var item in invoiceItems)
            {

                ;
                BatchSimpleReadDTO batch = await _batchesService.getBatchSimpleInfo(item.BatchId, con, tran);
                if (batch==null||item.PurchasePrice!=batch.PurchasePrice||item.Quantity>batch.Quantity)
                    throw new ArgumentException("some items added with invalid Batches or non avilable batches or quantity");
                if (!await _batchesService.UpdateQuantityForInvoices(new BatchUpdateQuantityDTO(item.BatchId, item.Quantity, currentUserId, DateTime.Now), enReasonOfMovement.ReturnPurchase, con, tran))
                    throw new ArgumentException("some atches withdraw failed");
            }

        }
        async Task IncreaseBatchesForReturnSaleInvoice(List<InvoiceItemAddDTO> invoiceItems, int currentUserId, SqlConnection con, SqlTransaction tran)
        {


            foreach (var item in invoiceItems)
            {

                
             
                if (!await _batchesService.UpdateQuantityForInvoices(new BatchUpdateQuantityDTO(item.BatchId, item.Quantity, currentUserId, DateTime.Now), enReasonOfMovement.ReturnSale, con, tran))
                    throw new ArgumentException("some atches withdraw failed");
            }

        }
        async Task createBatchesInPurchaseInvoice(List<InvoiceItemAddDTO> invoiceItems,int createdByUserId,SqlConnection con,SqlTransaction tran)
        {
            foreach (var item in invoiceItems)
            {
                int batchId =await _batchesService.Add(new BatchAddDTO(item.ProductId, item.Quantity, item.PurchasePrice, createdByUserId),con,tran);
                if (batchId<0)
                    throw new ArgumentException("some batches Added failed");
                item.BatchId = batchId;

            }
           
        }
        async Task AddAllInvoiceItems(List<InvoiceItemAddDTO> invoiceItems,SqlConnection con,SqlTransaction tran)
        {
            foreach (var item in invoiceItems)
            {
              
               int id=await _invoiceItemDataAccess.Add(item,con,tran);
                if(id<0)
                    throw new ArgumentException("failed add some Invoice Items");
            }
          
        }

        public async Task<int> AddPurchaseInvoice(InvoiceAddDTO invoice,List<InvoiceItemAddDTO>invoiceItems)
        {
            int invoiceId = -1;
            HandleDuplicateItemsInPurchaseInvoice(invoiceItems);
            try
            {
                if (invoice.TypeId!=(int)enInvoiceType.Purchase||invoice.PrevInvoiceId!=null)
                    throw new ArgumentException("this function for purchase invoices Only");
                if (!isPurchaseInvoiceItemsValid(invoiceItems))
                    throw new ArgumentException("not valid values in invoice items");
                using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString)) {
                    await con.OpenAsync();
                    using (SqlTransaction tran = con.BeginTransaction()) {

                     
                        try
                        {
                            await createBatchesInPurchaseInvoice(invoiceItems, invoice.CreatedByUserId, con, tran);
    
                            invoice.TotalPurchasePrice=invoiceItems.Sum(n=>n.PurchasePrice*n.Quantity);
                            invoice.TotalSalePrice=null;
                             invoiceId=await _invoiceDataAccess.Add(invoice,con,tran);
                            if (invoiceId<0)
                                throw new ArgumentException("failed add main Invoice");
                            invoiceItems.ForEach(item => item.InvoiceId=invoiceId);
                            await AddAllInvoiceItems(invoiceItems, con, tran);
                            
                            tran.Commit();

                        }
                        catch (Exception ex) {
                        tran.Rollback();
                        throw ;
                        
                        
                        }


                    
                    }

                
                }
            }
            catch(Exception e)
            {
                throw;
            }
            return invoiceId;
        }
        public async Task<int> AddSaleInvoice(InvoiceAddDTO invoice, List<InvoiceItemAddDTO> invoiceItems)
        {
            int invoiceId = -1;
            HandleDuplicateItemsInInvoiceUnlessPurchase( invoiceItems);
            try
            {
                if (invoice.TypeId!=(int)enInvoiceType.Sale||invoice.PrevInvoiceId!=null)
                    throw new ArgumentException("this function for Sales invoices Only");
                if (!isSaleInvoiceItemsValid(invoiceItems))
                    throw new ArgumentException("this items have invalid fields");
                using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString)) {
                        await con.OpenAsync();
                    using (SqlTransaction tran = con.BeginTransaction()) {
                        try
                        {
                            await WithdrawFromBatchesForSaleInvoice(invoiceItems,invoice.CreatedByUserId, con, tran);
                            invoice.TotalPurchasePrice=invoiceItems.Sum(n => n.PurchasePrice*n.Quantity);
                            invoice.TotalSalePrice=invoiceItems.Sum(n => n.SalePrice*n.Quantity); ;
                            invoiceId=await _invoiceDataAccess.Add(invoice, con, tran);
                            if (invoiceId<0)
                                throw new ArgumentException("failed add main Invoice");
                            invoiceItems.ForEach(item => item.InvoiceId=invoiceId);
                            await AddAllInvoiceItems(invoiceItems, con, tran);
                            tran.Commit();

                        }
                        catch { 
                        
                        tran.Rollback();
                            throw;
                        
                        }
                    
                    
                    
                    
                    
                    }
                
                
                
                }
                
                    }
            catch (Exception ex) {
                throw;
            }
            return invoiceId;
        }
         async Task<InvoiceSimpleReadDTO> getInvoiceSimpleInfo(int invoiceId,SqlConnection con,SqlTransaction tran)
        {

            InvoiceSimpleReadDTO invoice=await _invoiceDataAccess.getInvoiceSimpleInfo(invoiceId, con, tran);
            if (invoice == null)
                throw new ArgumentException(" Invoice not found");
            invoice.Items=await _invoiceItemDataAccess.getInvoiceItems(invoiceId, con, tran);
            if(invoice.Items==null)
            throw new ArgumentException("this haven't any Items");
            return invoice;
        }
        async Task<(InvoiceSimpleReadDTO invoice,List<InvoiceItemSimpleReadDTO>items)> getInvoiceSimpleInfoWithAvilableQuantitiesForReturnSale(int invoiceId, SqlConnection con, SqlTransaction tran)
        {

            InvoiceSimpleReadDTO invoice = await _invoiceDataAccess.getInvoiceSimpleInfo(invoiceId, con, tran);
            if (invoice == null)
                throw new ArgumentException(" Invoice not found");
            List<InvoiceItemSimpleReadDTO> items=await _invoiceItemDataAccess.getRemainderOfItemsQuantityToReturn(invoiceId,con,tran);
            return (invoice,items);
        }
        public async Task<int> AddReturnSaleInvoice(InvoiceAddDTO invoice, List<InvoiceItemAddDTO> invoiceItems)
        {
            HandleDuplicateItemsInInvoiceUnlessPurchase( invoiceItems);
            int invoiceId = -1;
            try { 
            if (invoice.PrevInvoiceId==null||invoice.TypeId!=(int)enInvoiceType.ReturnSale)
                throw new ArgumentException("this function for return sale invoices only");
                using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString))
                { await con.OpenAsync();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            (InvoiceSimpleReadDTO prevInvoice, List<InvoiceItemSimpleReadDTO> Items) prevInvoiceDetails = await getInvoiceSimpleInfoWithAvilableQuantitiesForReturnSale((int)invoice.PrevInvoiceId, con, tran);
                            if (prevInvoiceDetails.prevInvoice.TypeId!=(int)enInvoiceType.Sale)
                                throw new ArgumentException("the prev Invoice isnt sale");
                            if (!isReturnSaleInvoiceItemsValid(invoiceItems, prevInvoiceDetails.Items))
                            {
                                throw new ArgumentException("items is not valid");
                            }
                            invoice.TotalPurchasePrice=invoiceItems.Sum(n => n.PurchasePrice*n.Quantity);
                            await IncreaseBatchesForReturnSaleInvoice(invoiceItems, invoice.CreatedByUserId, con, tran);
                            invoiceId=await _invoiceDataAccess.Add(invoice, con, tran);
                            if (invoiceId<0)
                                throw new ArgumentException("failed add main Invoice");
                            invoiceItems.ForEach(item => item.InvoiceId=invoiceId);
                            await AddAllInvoiceItems(invoiceItems, con, tran);
                            tran.Commit();
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch { throw; }
            return invoiceId;
        }
        public async Task<int> AddReturnPurchaseInvoice(InvoiceAddDTO invoice, List<InvoiceItemAddDTO> invoiceItems)
        {
            HandleDuplicateItemsInInvoiceUnlessPurchase(invoiceItems);
            int invoiceId = -1;
            try
            {
       
                if (invoice.PrevInvoiceId==null||invoice.TypeId!=(int)enInvoiceType.ReturnPurchase)
                    throw new ArgumentException("this function for return purchase invoices only");
              
                using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            InvoiceSimpleReadDTO prevInvoice = await getInvoiceSimpleInfo((int)invoice.PrevInvoiceId, con, tran);
                            if (prevInvoice.TypeId!=(int)enInvoiceType.Purchase)
                                throw new ArgumentException("the prev Invoice isnt purchase");
                            if (!isReturnPurchaseInvoiceItemsValid(invoiceItems,prevInvoice.Items))
                                throw new ArgumentException("items is not valid");
                            await WithdrawFromBatchesForReturnPurchaseInvoice(invoiceItems, invoice.CreatedByUserId, con, tran);
                            invoice.TotalPurchasePrice=invoiceItems.Sum(n => n.PurchasePrice*n.Quantity);
                            invoice.TotalSalePrice=invoiceItems.Sum(n => n.SalePrice*n.Quantity);
                            invoiceId=await _invoiceDataAccess.Add(invoice, con, tran);
                            if (invoiceId<0)
                                throw new ArgumentException("failed add main Invoice");
                            invoiceItems.ForEach(item => item.InvoiceId=invoiceId);
                            await AddAllInvoiceItems(invoiceItems, con, tran);
                            tran.Commit();
                        }
                        catch (Exception ex) { tran.Rollback(); throw; }

                    }
                }

            }
            catch
            {
                throw;
            }

            return invoiceId;
        }
        public async Task<int> AddExpenseInvoice(InvoiceAddDTO invoice)
        {
            int invoiceId = -1;
            if (invoice.TypeId!=(int)enInvoiceType.Expenses||invoice.PrevInvoiceId!=null||invoice.TotalSalePrice!=null)
                throw new ArgumentException("this function for Expense invoices Only");
           invoiceId=await _invoiceDataAccess.Add(invoice);
      
            return invoiceId;
        }
        public async Task<InvoiceReadDTO> getInvoiceWithDetails(int invoiceId)
        {
            InvoiceReadDTO invoice=await _invoiceDataAccess.getInvoiceWithDetails(invoiceId);
            if (invoice==null) throw new ArgumentException("not found");
            return invoice;
        }
        public async Task<MoneyFlowReadDTO> getMoneyFlowBetween(DateTime start, DateTime end)
        {
            MoneyFlowReadDTO moneyFlow=await _invoiceDataAccess.getMoneyFlowBetween(start, end);
            if (moneyFlow==null)
                throw new ArgumentException("failed get money flow");
            return moneyFlow;
        }
        public async Task<MoneyFlowReadDTO> getSalesMoneyFlowBetween(DateTime start, DateTime end)
        {
            MoneyFlowReadDTO moneyFlow = await _invoiceDataAccess.getSalesMoneyFlowBetween(start, end);
            if (moneyFlow==null)
                throw new ArgumentException("failed get money flow");
            return moneyFlow;
        }

        public async Task<(List<InvoiceReadDTO> invoices, int count)> getAllInvoicesWithFilters(byte? invoiceTypeId, (int? prevId, bool isNullInFilter) prevInvoiceId, int? userId, (DateTime from, DateTime to)? timeInterval, int pageNum, int pageSize)
        {
            return await _invoiceDataAccess.getAllInvoicesWithFilters(invoiceTypeId, prevInvoiceId, userId, timeInterval, pageNum, pageSize);
            
        }

    }
}
