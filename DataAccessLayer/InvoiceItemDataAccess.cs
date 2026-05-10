using SharedLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class InvoiceItemDataAccess
    {
        public async Task<int> Add(InvoiceItemAddDTO invoiceItem,SqlConnection con,SqlTransaction tran)
        {int id = -1;
            string query = @"INSERT INTO [dbo].[InvoiceItems]
           ([InvoiceId]
           ,[BatchID]
           ,[PurchasePrice]
           ,[SalePrice]
           ,[Quantity])
     VALUES
           (@InvoiceId
           ,@BatchID
           ,@PurchasePrice
           ,@SalePrice
           ,@Quantity);
		   select SCOPE_IDENTITY();";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con, tran))
                {
                  cmd.Parameters.AddWithValue("@InvoiceId", invoiceItem.InvoiceId);
                    cmd.Parameters.AddWithValue("@BatchID", invoiceItem.BatchId);
                    cmd.Parameters.AddWithValue("@PurchasePrice", invoiceItem.PurchasePrice);
                    cmd.Parameters.AddWithValue("@SalePrice", (object)invoiceItem.SalePrice??DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", invoiceItem.Quantity);
                    object result = await cmd.ExecuteScalarAsync();
                    if (result != null&&result!=DBNull.Value)
                    {
                        id=Convert.ToInt32(result);
                    }

                }
            }
            catch(Exception e) { throw; }
            return id;
        }
        public async Task<List<InvoiceItemReadDTO>> getInvoiceItems(int invoiceId,SqlConnection con)
        {
            List<InvoiceItemReadDTO> invoiceItems =null;
            string query = @"select*from InvoiceItems where InvoiceId=@InvoiceId";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            invoiceItems = new List<InvoiceItemReadDTO>();
                            while (reader.Read()) {
                                invoiceItems.Add(new InvoiceItemReadDTO((int)reader["ItemId"], (int)reader["InvoiceId"], (int)reader["batchId"], (decimal)reader["PurchasePrice"],
                                    reader["SalePrice"]==DBNull.Value ? null : (decimal?)reader["SalePrice"], (decimal)reader["Quantity"]));
                            
                            }
                        }

                    }
                }
            }
            catch(Exception e) { throw; }
            return invoiceItems;

        }
        public async Task<List<InvoiceItemReadDTO>> getInvoiceItems(int invoiceId, SqlConnection con,SqlTransaction tran)
        {
            List<InvoiceItemReadDTO> invoiceItems = null;
            string query = @"select*from InvoiceItems where InvoiceId=@InvoiceId";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con,tran))
                {
                    cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            invoiceItems = new List<InvoiceItemReadDTO>();
                            while (reader.Read())
                            {
                                invoiceItems.Add(new InvoiceItemReadDTO((int)reader["ItemId"], (int)reader["InvoiceId"], (int)reader["batchId"], (decimal)reader["PurchasePrice"],
                                    reader["SalePrice"]==DBNull.Value ? null : (decimal?)reader["SalePrice"], (decimal)reader["Quantity"]));

                            }
                        }

                    }
                }
            }
            catch (Exception e) { throw; }
            return invoiceItems;

        }
        public async Task<List<InvoiceItemSimpleReadDTO>> getRemainderOfItemsQuantityToReturn(int MainInvoiceID,SqlConnection con,SqlTransaction tran)
        {
            List<InvoiceItemSimpleReadDTO> AvilableItemsQuantity = null;
            string query = @"with returnItems as(
select
it.BatchID,it.Quantity
from 
InvoiceItems it
join Invoices i 
on it.InvoiceId=i.InvoiceId
where prevInvoiceId=@InvoiceId

)
select BatchID,PurchasePrice,(Quantity-ISNULL((select
Sum(Quantity) from returnItems ri where i.BatchID=ri.BatchID 
),0)) as Quantity from InvoiceItems i where InvoiceId=@InvoiceId";
            try {
               using(SqlCommand cmd = new SqlCommand(query, con, tran))
                {
                    cmd.Parameters.AddWithValue("@InvoiceId", MainInvoiceID);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync()) {
                        if (reader.HasRows) {
                       AvilableItemsQuantity=new List<InvoiceItemSimpleReadDTO>();
                        }
                        while (reader.Read())
                        {
                            AvilableItemsQuantity.Add(new InvoiceItemSimpleReadDTO((int)reader["batchId"], (decimal)reader["purchasePrice"], (decimal)reader["Quantity"]));
                        }
                    
                    }
                }
            
            }catch (Exception e) { throw; }   
            return AvilableItemsQuantity;
        }
    }
}
