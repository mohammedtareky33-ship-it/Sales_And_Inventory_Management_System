using DataAccessLayer;
using SharedLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuisnessLayer
{
    public class ProductsService
    {
        ProductsDataAccess _ProductsDataAccess=new ProductsDataAccess();
        bool IsValidToAdd(ProductAddDTO product)
        {
            return product.ProductName.Length > 3;
        }
        bool HasPermissions(int permissions)
        {
            return Permissions.HasPermission( permissions, Permissions.enPermissions.Products);
        }
        public  async Task<int> Add(ProductAddDTO product,int permissions)
        {
            if (!IsValidToAdd(product))
                throw new Exception("this Product didnt valid To Add");
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
           return await _ProductsDataAccess.Add(product);
        }
        public  async Task<ProductReadDTO> getProduct(int productId, int permissions)
        {
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
            return await _ProductsDataAccess.getProduct(productId);
        }
        public  async Task<ProductReadDTO> getProduct(string productName, int permissions)
        {
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
            return await _ProductsDataAccess.getProduct(productName);
        }
        public  async Task<(List<ProductReadDTO> products, int countAll)> getAllProducts(int pageNum,int pageSize,int permissions)
        {
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
            return await _ProductsDataAccess.getAllProducts(pageNum,pageSize);
        }
        public  async Task<bool> Update(ProductUpdateDTO product, int permissions)
        {
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
            return await _ProductsDataAccess.Update(product);
        }
        public  async Task<bool> Delete(int productId, int permissions)
        {
            if (!HasPermissions(permissions))
                throw new UnauthorizedAccessException("this User didnt have permissions To Access Products");
            return await _ProductsDataAccess.Delete(productId);
        }
        public async Task<bool> isProductExist(string productName)
        {
           return await _ProductsDataAccess.isProductExist(productName);
        }
        public async Task<bool> isProductExist(int productId)
        {
            return await _ProductsDataAccess.isProductExist(productId);
        }
        public async Task<bool> isProductExist(int productId,SqlConnection con,SqlTransaction tran)
        {
            return await _ProductsDataAccess.isProductExist(productId,con,tran);
        }
    }
}
