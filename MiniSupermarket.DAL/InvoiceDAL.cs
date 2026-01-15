using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using MiniSupermarket.Entities;

namespace MiniSupermarket.DAL
{
    public class InvoiceDAL
    {
        // CREATE: Thêm hóa đơn + chi tiết + trừ tồn kho 
        public bool Insert(Invoice invoice)
        {
            using (var context = new SupermarketContext())
            using (var tx = context.Database.BeginTransaction()) //  bắt đầu transaction
            {
                try
                {
                    // Giữ lại danh sách chi tiết gốc
                    var originalDetails = invoice.Details?.ToList() ?? new List<InvoiceDetail>();

                    // Ngắt liên kết để EF không cascade save
                    invoice.Details = null;

                    // Reset ID hóa đơn
                    invoice.InvoiceID = 0;

                    // Thêm hóa đơn
                    context.Invoices.Add(invoice);
                    context.SaveChanges(); 

                    // Tạo chi tiết mới hoàn toàn
                    var newDetails = originalDetails.Select(d => new InvoiceDetail
                    {
                        ProductID = d.ProductID,
                        Quantity = d.Quantity,
                        Price = d.Price,
                        InvoiceID = invoice.InvoiceID
                        // KHÔNG gán InvoiceDetailID
                    }).ToList();

                    // Thêm chi tiết + trừ tồn kho
                    foreach (var detail in newDetails)
                    {
                        context.InvoiceDetails.Add(detail);

                        var product = context.Products.Find(detail.ProductID);
                        if (product == null)
                            throw new InvalidOperationException($"ProductID={detail.ProductID} không tồn tại.");
                        if (product.Quantity < detail.Quantity)
                            throw new InvalidOperationException($"Không đủ tồn kho cho ProductID={detail.ProductID}.");

                        product.Quantity -= detail.Quantity;
                        context.Entry(product).State = EntityState.Modified;
                    }

                    context.SaveChanges();

                    tx.Commit();   //  commit transaction: xác nhận toàn bộ thay đổi
                    return true;
                }
                catch
                {
                    tx.Rollback(); //  rollback transaction: hủy toàn bộ nếu có lỗi
                    throw;
                }
            }
        }

        // READ: Lấy tất cả hóa đơn kèm chi tiết
        public List<Invoice> GetAll()
        {
            using (var context = new SupermarketContext())
            {
                return context.Invoices
                              .Include(i => i.Details)
                              .Include(i => i.Employee) 
                              .OrderByDescending(i => i.InvoiceDate)
                              .ToList();
            }
        }
    }
}








