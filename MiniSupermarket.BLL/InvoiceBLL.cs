using System;
using System.Collections.Generic;
using MiniSupermarket.DAL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.BLL
{
    public class InvoiceBLL
    {
        private readonly InvoiceDAL _dal = new InvoiceDAL();

        public bool CreateInvoice(Invoice invoice)
        {
            if (invoice == null) throw new ArgumentNullException(nameof(invoice));
            if (invoice.Details == null || invoice.Details.Count == 0)
                throw new InvalidOperationException("Invoice must contain at least one item.");

            // ✅ nếu DAL ném lỗi thì để lỗi đi ra ngoài
            return _dal.Insert(invoice);
        }

        public List<Invoice> GetAllInvoices()
        {
            return _dal.GetAll();
        }
    }
}

