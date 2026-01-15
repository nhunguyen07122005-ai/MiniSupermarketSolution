using System;
using System.Linq;
using System.Windows.Forms;
using MiniSupermarket.BLL;
using ClosedXML.Excel;
using System.IO;

namespace MiniSupermarket.UI
{
    public partial class ReportForm : Form
    {
        private readonly ReportBLL _reportBLL = new ReportBLL();

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            dtpNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpNgay.Value.Date;
                DateTime endDate = dtpDenNgay.Value.Date.AddDays(1);

                var invoices = _reportBLL.GetInvoices(startDate, endDate);

                dgvReport.AutoGenerateColumns = true;

                dgvReport.DataSource = invoices
                    .Select(inv => new
                    {
                        inv.InvoiceID,
                        inv.InvoiceDate,
                        EmployeeName = inv.Employee != null ? inv.Employee.EmployeeName : "(Không rõ)", // ✅ đổi ID thành tên
                        inv.CustomerName,
                        TotalAmount = inv.TotalAmount ?? 0
                    })
                    .OrderBy(inv => inv.InvoiceDate)
                    .ToList();

                decimal total = invoices.Sum(r => r.TotalAmount ?? 0);
                lblTongDoanhThu.Text = $"Tổng doanh thu từ {dtpNgay.Value:dd/MM/yyyy} đến {dtpDenNgay.Value:dd/MM/yyyy}: {total:N0} VND";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                                "Lỗi khi thống kê",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpNgay.Value.Date;
            DateTime endDate = dtpDenNgay.Value.Date;

            using (var workbook = new XLWorkbook())
            {
                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    var invoices = _reportBLL.GetInvoices(date.Date, date.Date.AddDays(1));
                    if (invoices.Count == 0) continue;

                    var worksheet = workbook.Worksheets.Add($"DoanhThu_{date:ddMMyyyy}");

                    // Tiêu đề cột
                    worksheet.Cell(1, 1).Value = "InvoiceID";
                    worksheet.Cell(1, 2).Value = "InvoiceDate";
                    worksheet.Cell(1, 3).Value = "EmployeeName"; // ✅ đổi cột thành tên nhân viên
                    worksheet.Cell(1, 4).Value = "CustomerName";
                    worksheet.Cell(1, 5).Value = "TotalAmount";

                    // Dữ liệu
                    int row = 2;
                    foreach (var inv in invoices)
                    {
                        worksheet.Cell(row, 1).Value = inv.InvoiceID;
                        worksheet.Cell(row, 2).Value = inv.InvoiceDate;
                        worksheet.Cell(row, 3).Value = inv.Employee != null ? inv.Employee.EmployeeName : "(Không rõ)";
                        worksheet.Cell(row, 4).Value = inv.CustomerName;
                        worksheet.Cell(row, 5).Value = inv.TotalAmount ?? 0;
                        row++;
                    }

                    decimal total = invoices.Sum(r => r.TotalAmount ?? 0);
                    worksheet.Cell(row + 1, 1).Value = $"Tổng doanh thu ngày {date:dd/MM/yyyy}:";
                    worksheet.Cell(row + 1, 2).Value = total;
                    worksheet.Cell(row + 1, 2).Style.NumberFormat.Format = "#,##0 VND";

                    worksheet.Columns().AdjustToContents(); // auto-fit cột
                }

                var saveDialog = new SaveFileDialog
                {
                    Filter = "Excel Workbook|*.xlsx",
                    Title = "Lưu báo cáo doanh thu nhiều ngày"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveDialog.FileName);
                    MessageBox.Show("Xuất Excel thành công!");
                }
            }
        }
    }
}







