using DataAccessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SharedLayer.ResonsOfStockMovementsClass;
namespace BuisnessLayer
{
    public class BatchesService
    {
        BatchesDataAccess _batchesDataAccess = new BatchesDataAccess();
        StockMovementDataAccess _stockMovementDataAccess = new StockMovementDataAccess();
        public async Task<int> Add(BatchAddDTO batch, SqlConnection con, SqlTransaction tran)
        {
            int batchid = -1;
            int stockMovementId = -1;
            if (batch.Quantity<=0)
            {
                throw new ArgumentException("Quantity Must be above than 0");
            }

            batch.LastUpdatedUserId=batch.CreatedByUserId;
            batch.AddDateTime=DateTime.Now;
            batch.LastUpdateDateTime=batch.AddDateTime;
            batchid =  await _batchesDataAccess.Add(batch, con, tran);
            if (batchid<1)
                throw new ArgumentException("failed Added batch");
            stockMovementId= await _stockMovementDataAccess.Add(new StockMovementAddDTO(batchid, true, batch.Quantity, batch.AddDateTime, (int)enReasonOfMovement.Purchase, batch.CreatedByUserId), con, tran);
            return batchid;
        }
        void UpdateQuantityValidation(decimal amount)
        {
       
            if (amount<=0)
            {
                throw new ArgumentException("amount must be above than 0 ");
            }
           
        }


         async Task<bool> UpdateQuantity(BatchUpdateQuantityDTO batch, enReasonOfMovement Reason,  SqlConnection con, SqlTransaction tran)
        {
            bool isUpdated = false;
            bool isIn = true;
            decimal amount=batch.Amount;
            try
            {
                UpdateQuantityValidation(batch.Amount);

                if (Reason==enReasonOfMovement.Purchase)
                    throw new ArgumentException("this Type not Updated quantity its for add only");
                else if (Reason==enReasonOfMovement.ReturnPurchase||Reason==enReasonOfMovement.Sale||Reason==enReasonOfMovement.DisposalStock)
                { batch.Amount=-batch.Amount;
                    isIn = false;
                }
                isUpdated=await _batchesDataAccess.UpdateQuantity(batch,con,tran);
                int movementId = await _stockMovementDataAccess.Add(new StockMovementAddDTO(batch.BatchId, isIn,amount, batch.LastUpdateDateTime,
                    (byte)Reason, batch.LastUpdatedUserId), con, tran);
                if (!isUpdated||movementId<0)
                    throw new Exception("Added is Failed");
                return isUpdated;
            }
            catch (Exception ex) { throw; }
    }
        public async Task<bool> DisposalStock(BatchUpdateQuantityDTO batch)
        {
            bool isUpdated = false;
            try
            {
                using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString))
                {
                    await con.OpenAsync();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            isUpdated=await UpdateQuantity(batch,enReasonOfMovement.DisposalStock,con,tran);
                            if (!isUpdated)
                            {
                                throw new Exception("Updated failed");
                            }
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex) { throw; }
            return isUpdated;
        }
      public  async Task<bool> UpdateQuantityForInvoices(BatchUpdateQuantityDTO batch, enReasonOfMovement Reason, SqlConnection con, SqlTransaction tran)
        {
            if (Reason==enReasonOfMovement.DisposalStock)
                throw new ArgumentException("its not invoice operation");
            return await UpdateQuantity(batch,Reason , con, tran);
        }
        public async Task<bool> UpdateSalePriceAndNotes(BatchUpdateSalePriceAndNotesDTO batch)
        {
        return await _batchesDataAccess.UpdateSalePriceAndNotes(batch);
        }
        public async Task<bool> ActivateBatchAndDeactivateOtherForProduct(int batchId)
        { 
            return await _batchesDataAccess.ActivateBatchAndDeactivateOtherForProduct(batchId);
        }
        public async Task<bool> DeactivateAllBatchesForProductId(int productId)
        {
            return await _batchesDataAccess.ActivateBatchAndDeactivateOtherForProduct(3);
        }
        public async Task<BatchSimpleReadDTO> getActiveBatchOfProduct(int productId)
        {
            BatchSimpleReadDTO batch = await _batchesDataAccess.getActiveBatchOfProduct(productId);
            if (batch == null)
                throw new ArgumentException("this product dosent have any active batches");
            return batch;
        }
        public async Task<BatchSimpleReadDTO> getBatchSimpleInfo(int batchId, SqlConnection con, SqlTransaction tran)
        {
            BatchSimpleReadDTO batch = await _batchesDataAccess.getBatchSimpleInfo(batchId,con,tran);
            if (batch == null)
                throw new ArgumentException("this batch isn't found");
            return batch;
        }
        public async Task<BatchReadDTO> getBatch(int batchId)
        {
            BatchReadDTO batch = await _batchesDataAccess.getBatch(batchId);
            if (batch == null)
                throw new ArgumentException("this batch isn't found");
            return batch;
        }
        public async Task<(List<BatchReadDTO> Batches, int Count)> getAllBatchesOfProduct(int productId, int pageNum, int pageSize)
        {
            ProductsService productsService = new ProductsService();

            if (!await productsService.isProductExist(productId))
                throw new ArgumentException("this product isnt existed");
           return await _batchesDataAccess.getAllBatchesOfProduct(productId, pageNum, pageSize);    
           
                
        }
        public async Task<(List<StockMovementReadDTO> Movements, int count)> getAllMovementsForBatchIdFiltered(int batchId, int? byUserId, byte? Reason, (DateTime from, DateTime to)? TimeInterval, int pageNum, int pageSize)
        { 
        
        return await _stockMovementDataAccess.getAllMovementsForBatchIdFiltered(batchId, byUserId, Reason, TimeInterval, pageNum, pageSize);
        }

        } 
}
