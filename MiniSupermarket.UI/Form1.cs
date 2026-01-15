using System;
using System.Windows.Forms;
using MiniSupermarket.BLL;
using MiniSupermarket.Entities;
using MiniSupermarket.UI; // thêm để gọi EmployeeForm

namespace MiniSupermarket.UI
{
    public partial class Form1 : Form
    {
        private readonly ProductBLL _bll = new ProductBLL();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi khởi tạo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _bll.GetAll();
        }

        private void ClearInputs()
        {
            txtProductID.Text = string.Empty;
            txtProductName.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
        }

        private bool ValidateProductInput(out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                error = "Tên sản phẩm không được để trống.";
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0m)
            {
                error = "Giá phải là số dương.";
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 0)
            {
                error = "Số lượng phải là số nguyên >= 0.";
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateProductInput(out string err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Product
            {
                ProductName = txtProductName.Text.Trim(),
                Price = decimal.Parse(txtPrice.Text.Trim()),
                Quantity = int.Parse(txtQuantity.Text.Trim())
            };

            try
            {
                _bll.Add(p);
                LoadProducts();
                ClearInputs();
                MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtProductID.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateProductInput(out string err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Product
            {
                ProductID = id,
                ProductName = txtProductName.Text.Trim(),
                Price = decimal.Parse(txtPrice.Text.Trim()),
                Quantity = int.Parse(txtQuantity.Text.Trim())
            };

            try
            {
                _bll.Update(p);
                LoadProducts();
                MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtProductID.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _bll.Delete(id);
                LoadProducts();
                ClearInputs();
                MessageBox.Show("Xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedId = 0;
                if (int.TryParse(txtProductID.Text, out int id))
                    selectedId = id;

                ClearInputs();
                LoadProducts();

                if (selectedId != 0 && dgvProducts.Rows.Count > 0)
                {
                    for (int i = 0; i < dgvProducts.Rows.Count; i++)
                    {
                        var row = dgvProducts.Rows[i];
                        int rowId = 0;
                        if (row.DataBoundItem is Product pb)
                        {
                            rowId = pb.ProductID;
                        }
                        else if (row.DataBoundItem is System.Data.DataRowView drv && drv.Row.Table.Columns.Contains("ProductID"))
                        {
                            rowId = Convert.ToInt32(drv["ProductID"]);
                        }

                        if (rowId == selectedId)
                        {
                            row.Selected = true;
                            if (row.Cells.Count > 0)
                            {
                                dgvProducts.CurrentCell = row.Cells[0];
                            }
                            dgvProducts.FirstDisplayedScrollingRowIndex = Math.Max(0, i - 1);
                            break;
                        }
                    }
                }
                else
                {
                    dgvProducts.ClearSelection();
                }

                txtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi làm mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = txtProductName.Text.Trim();
            try
            {
                if (string.IsNullOrEmpty(kw))
                    LoadProducts();
                else
                    dgvProducts.DataSource = _bll.Search(kw);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi khi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            try
            {
                var pb = dgvProducts.CurrentRow.DataBoundItem as Product;
                if (pb != null)
                {
                    txtProductID.Text = pb.ProductID.ToString();
                    txtProductName.Text = pb.ProductName;
                    txtPrice.Text = pb.Price.ToString();
                    txtQuantity.Text = pb.Quantity.ToString();
                    return;
                }

                var drv = dgvProducts.CurrentRow.DataBoundItem as System.Data.DataRowView;
                if (drv != null)
                {
                    txtProductID.Text = drv["ProductID"].ToString();
                    txtProductName.Text = drv["ProductName"].ToString();
                    txtPrice.Text = drv["Price"].ToString();
                    txtQuantity.Text = drv["Quantity"].ToString();
                }
            }
            catch
            {
                // ignore binding errors
            }
        }

        private void btnCreateInvoice_Click(object sender, EventArgs e)
        {
            var invoiceForm = new CreateInvoiceForm();
            var result = invoiceForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportForm();
            reportForm.ShowDialog();
        }

        // ✅ Mở form quản lý nhân viên
        private void btnEmployeeForm_Click(object sender, EventArgs e)
        {
            var empForm = new EmployeeForm();
            empForm.ShowDialog();
        }
    }
}

