using System;
using System.Collections.Generic;
using System.Linq;              // cần để dùng LINQ (FirstOrDefault, Select, Sum)
using System.Windows.Forms;
using MiniSupermarket.BLL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.UI
{
    public partial class CreateInvoiceForm : Form
    {
        private readonly ProductBLL _productBLL = new ProductBLL();
        private readonly InvoiceBLL _invoiceBLL = new InvoiceBLL();
        private readonly EmployeeBLL _employeeBLL = new EmployeeBLL();

        // Danh sách chi tiết chỉ lưu dữ liệu tạm, KHÔNG gán InvoiceDetailID
        private List<InvoiceDetail> _details = new List<InvoiceDetail>();

        public CreateInvoiceForm()
        {
            InitializeComponent();
        }

        private void CreateInvoiceForm_Load(object sender, EventArgs e)
        {
            var products = _productBLL.GetAllProducts();
            cboProduct.DataSource = products;
            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductID";

            var employees = _employeeBLL.GetAll();
            cboEmSelect.DataSource = employees;
            cboEmSelect.DisplayMember = "EmployeeName";
            cboEmSelect.ValueMember = "EmployeeID";

            dgvDetails.AutoGenerateColumns = true;
            lblTotal.Text = "0 VND";
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedValue == null) return;

            int productId = (int)cboProduct.SelectedValue;
            int quantity = (int)numQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0");
                return;
            }

            var product = _productBLL.GetProductById(productId);

            var existing = _details.FirstOrDefault(d => d.ProductID == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
                existing.Price = product.Price ?? 0;
            }
            else
            {
                // ✅ KHÔNG gán InvoiceDetailID, chỉ lưu dữ liệu cần thiết
                _details.Add(new InvoiceDetail
                {
                    ProductID = productId,
                    Quantity = quantity,
                    Price = product.Price ?? 0,
                    InvoiceID = 0 // để EF tự set sau khi lưu Invoice
                });
            }

            dgvDetails.DataSource = null;
            dgvDetails.DataSource = _details.Select(d => new
            {
                d.ProductID,
                ProductName = _productBLL.GetProductById(d.ProductID).ProductName,
                Quantity = d.Quantity,
                Price = d.Price ?? 0,
                LineTotal = d.LineTotal
            }).ToList();

            lblTotal.Text = $"{_details.Sum(d => d.LineTotal):N0} VND";
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            if (_details.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm nào!");
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Vui lòng nhập tên người mua.");
                return;
            }

            if (cboEmSelect.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên thanh toán.");
                return;
            }

            foreach (var d in _details)
            {
                d.Price = d.Price ?? 0;
                d.InvoiceDetailID = 0; // ✅ reset để chắc chắn EF coi là entity mới
            }

            var invoice = new Invoice
            {
                InvoiceID = 0, // EF coi là entity mới
                InvoiceDate = DateTime.Now,
                EmployeeID = (int)cboEmSelect.SelectedValue,
                CustomerName = customerName,
                TotalAmount = _details.Sum(d => d.LineTotal),
                Details = _details
            };

            try
            {
                bool success = _invoiceBLL.CreateInvoice(invoice);

                if (success)
                {
                    MessageBox.Show("Lưu hóa đơn thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lưu hóa đơn thất bại! Vui lòng thử lại.");
                }
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                while (inner.InnerException != null)
                    inner = inner.InnerException;

                MessageBox.Show(inner.ToString(), "Chi tiết lỗi đầy đủ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}











