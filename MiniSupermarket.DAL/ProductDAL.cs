using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using MiniSupermarket.Entities;

namespace MiniSupermarket.DAL
{
    public class ProductDAL
    {
        // READ: Lấy tất cả sản phẩm
        public List<Product> GetAll()
        {
            using (var context = new SupermarketContext())
            {
                return context.Products.ToList();
            }
        }

        // CREATE: Thêm sản phẩm
        public void Insert(Product p)
        {
            using (var context = new SupermarketContext())
            {
                context.Products.Add(p);
                context.SaveChanges();
            }
        }

        // UPDATE: Sửa sản phẩm
        public void Update(Product p)
        {
            using (var context = new SupermarketContext())
            {
                context.Entry(p).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        // DELETE: Xóa sản phẩm
        public void Delete(int productId)
        {
            using (var context = new SupermarketContext())
            {
                var product = context.Products.Find(productId);
                if (product != null)
                {
                    context.Products.Remove(product);
                    context.SaveChanges();
                }
            }
        }

        // SEARCH: Tìm kiếm theo tên sản phẩm
        public List<Product> Search(string keyword)
        {
            using (var context = new SupermarketContext())
            {
                return context.Products
                              .Where(p => p.ProductName.Contains(keyword))
                              .ToList();
            }
        }

        // GET BY ID: Lấy sản phẩm theo mã
        public Product GetById(int id)
        {
            using (var context = new SupermarketContext())
            {
                return context.Products.Find(id);
            }
        }
    }
}

