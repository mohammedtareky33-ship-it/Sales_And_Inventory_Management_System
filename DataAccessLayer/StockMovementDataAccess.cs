using SharedLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class StockMovementDataAccess
    {
        public async Task<int> Add(StockMovementAddDTO stockMovement,SqlConnection con,SqlTransaction tran)
        {
            int Id = -1;
            string query = @"INSERT INTO [dbo].[stockMonvements]
           ([BatchId]
           ,[IsIn]
           ,[Quantity]
           ,[PurchasePrice]
       
           ,[DateTimeMove]
           ,[Reason]
           ,[CreatedByUserId])
     VALUES(
@BatchId
           ,@IsIn
           ,@Quantity
           ,(select purchasePrice from batches where batchId=@BatchId)
            
           ,@DateTimeMove
           ,@Reason
           ,@CreatedByUserId
);
select SCOPE_IDENTITY();

";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con, tran))
                {
                    cmd.Parameters.AddWithValue("@BatchId", stockMovement.BatchId);
                    cmd.Parameters.AddWithValue("@IsIn", stockMovement.IsIn);
                    cmd.Parameters.AddWithValue("@Quantity", stockMovement.Quantity);
               
             
                    cmd.Parameters.AddWithValue("@DateTimeMove", stockMovement.DateTimeMove);
                    cmd.Parameters.AddWithValue("@Reason", stockMovement.Reason);
                    cmd.Parameters.AddWithValue("@CreatedByUserId", stockMovement.CreatedByUserId);

                    object result = await cmd.ExecuteScalarAsync();
                    if (result != null||result!=DBNull.Value)
                    {
                        Id=Convert.ToInt32(result);
                    }
                    else
                    {
                        throw new Exception("Adding Stock Movement Failed Data Access");
                    }
                }

            }
            catch (Exception ex) {
                throw;
            }
            
          
            return Id;
        }
        public async Task<(List<StockMovementReadDTO>Movements,int count)> getAllMovementsForBatchIdFiltered(int batchId,int?byUserId,byte?Reason,(DateTime from,DateTime to)?TimeInterval,int pageNum,int pageSize)
        {
            string additionalWhereQueries = "", countQuery= "select count(*) from stockMonvements s where BatchId=@batchId";
            (List<StockMovementReadDTO> Movements, int count) allMovements=(new List<StockMovementReadDTO>(),0);
            string query = @"select s.id,s.BatchId,s.IsIn,s.Quantity,s.PurchasePrice,s.DateTimeMove,s.Reason,s.CreatedByUserId ,u.UserName as createdByUsername
from stockMonvements s join Users u on s.CreatedByUserId=u.UserId 
where BatchId=@batchId ";

            if (byUserId.HasValue)
                additionalWhereQueries +=" and s.CreatedByUserId=@CreatedByUserId";
            if (Reason.HasValue)
                additionalWhereQueries +=" and Reason=@Reason ";
            if (TimeInterval.HasValue)
                additionalWhereQueries +=" and DateTimeMove between @start and @end ";

            query+=additionalWhereQueries+@" order by s.Id 

offset (@pageNum-1)*@pageSize Rows
fetch next @pageSize rows only;";
            query+= countQuery+additionalWhereQueries;
            using (SqlConnection con = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                await con.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CreatedByUserId", byUserId);
                    cmd.Parameters.AddWithValue("@batchId", batchId);
                    cmd.Parameters.AddWithValue("@Reason", Reason);
                    cmd.Parameters.AddWithValue("@pageNum", pageNum);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    if (TimeInterval.HasValue) { 
                    cmd.Parameters.AddWithValue("@start",TimeInterval.Value.from);
                        cmd.Parameters.AddWithValue("@end", TimeInterval.Value.to);

                    }
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync()) {
                        while (reader.Read()) {
                            allMovements.Movements.Add(new StockMovementReadDTO((int)reader["id"],
                (int)reader["BatchId"],
                (bool)reader["IsIn"],
                (decimal)reader["Quantity"],
                (decimal)reader["PurchasePrice"],
                (DateTime)reader["DateTimeMove"],
               (byte)reader["Reason"],
                (int)reader["CreatedByUserId"],
                (string)reader["createdByUsername"]));
                        }
                        if (reader.NextResult()) {
                            if (reader.Read()) {
                                allMovements.count=(int)reader[0];
                            
                            }
                        
                        }
                    
                    }

                }
                return allMovements;
            }
        }
        
     

    }
}
