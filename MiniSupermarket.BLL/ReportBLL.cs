using System;
using System.Collections.Generic;
using MiniSupermarket.DAL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.BLL
{
    public class ReportBLL
    {
        private readonly ReportDAL _dal = new ReportDAL();

        public List<Invoice> GetInvoices(DateTime from, DateTime to)
        {
            return _dal.GetInvoicesForPeriod(from, to);
        }

        public List<Tuple<DateTime, decimal>> GetDailyRevenue(DateTime from, DateTime to)
        {
            return _dal.GetDailyRevenue(from, to);
        }

        public decimal GetTotalSales(DateTime from, DateTime to)
        {
            return _dal.GetTotalSales(from, to);
        }
    }
}