using System.Collections.Generic;
using MiniSupermarket.DAL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.BLL
{
    public class ProductBLL
    {
        private readonly ProductDAL dal = new ProductDAL();

        // READ
        public List<Product> GetAll()
        {
            return dal.GetAll();
        }

        // CREATE
        public void Add(Product p)
        {
            dal.Insert(p);
        }

        // UPDATE
        public void Update(Product p)
        {
            dal.Update(p);
        }

        // DELETE
        public void Delete(int productId)
        {
            dal.Delete(productId);
        }

        // SEARCH
        public List<Product> Search(string keyword)
        {
            return dal.Search(keyword);
        }

        // ✅ Thêm mới: lấy toàn bộ sản phẩm (dùng cho ComboBox)
        public List<Product> GetAllProducts()
        {
            return dal.GetAll();
        }

        // ✅ Thêm mới: lấy sản phẩm theo ID (dùng để lấy giá)
        public Product GetProductById(int id)
        {
            return dal.GetById(id);
        }
    }
}


