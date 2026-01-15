using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using MiniSupermarket.Entities;

namespace MiniSupermarket.DAL
{
    public class ReportDAL
    {
        public List<Invoice> GetInvoicesForPeriod(DateTime from, DateTime to)
        {
            using (var context = new SupermarketContext())
            {
                DateTime toDate = to.Date.AddDays(1); // ✅ xử lý ngoài LINQ

                var invoices = context.Invoices
                    .Include(i => i.Details)
                    .Include(i => i.Employee) // ✅ để lấy tên nhân viên
                    .Where(i => i.InvoiceDate >= from.Date && i.InvoiceDate < toDate)
                    .OrderByDescending(i => i.InvoiceDate)
                    .ToList();

                foreach (var inv in invoices)
                {
                    decimal sum = inv.Details.Sum(d => d.Quantity * (d.Price ?? 0m));
                    inv.TotalAmount = sum;
                }

                return invoices;
            }
        }

        public List<Tuple<DateTime, decimal>> GetDailyRevenue(DateTime from, DateTime to)
        {
            using (var context = new SupermarketContext())
            {
                DateTime toDate = to.Date.AddDays(1); // ✅ xử lý ngoài LINQ

                var query = context.Invoices
                    .Where(i => i.InvoiceDate >= from.Date && i.InvoiceDate < toDate)
                    .GroupBy(i => DbFunctions.TruncateTime(i.InvoiceDate))
                    .Select(g => new
                    {
                        Day = g.Key.Value,
                        Revenue = g.Sum(i => (decimal?)i.TotalAmount) ?? 0m
                    })
                    .OrderBy(x => x.Day)
                    .ToList();

                var list = new List<Tuple<DateTime, decimal>>();
                foreach (var item in query)
                {
                    list.Add(Tuple.Create(item.Day, item.Revenue));
                }
                return list;
            }
        }

        public decimal GetTotalSales(DateTime from, DateTime to)
        {
            using (var context = new SupermarketContext())
            {
                DateTime toDate = to.Date.AddDays(1); // ✅ xử lý ngoài LINQ

                return context.Invoices
                    .Where(i => i.InvoiceDate >= from.Date && i.InvoiceDate < toDate)
                    .Sum(i => (decimal?)i.TotalAmount) ?? 0m;
            }
        }
    }
}





