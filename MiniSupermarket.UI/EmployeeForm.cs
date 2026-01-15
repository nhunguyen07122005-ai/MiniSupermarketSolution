using System;
using System.Windows.Forms;
using MiniSupermarket.BLL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.UI
{
    public partial class EmployeeForm : Form
    {
        private readonly EmployeeBLL _bll = new EmployeeBLL();

        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            dgvEmpList.DataSource = null;
            dgvEmpList.DataSource = _bll.GetAll();
        }

        private void ClearInputs()
        {
            txtEmpCode.Text = "";
            txtEmpFullName.Text = "";
            txtEmpPhone.Text = "";
            txtEmpRole.Text = "";
        }

        private void btnEmpAdd_Click(object sender, EventArgs e)
        {
            var emp = new Employee
            {
                EmployeeName = txtEmpFullName.Text.Trim(),
                Phone = txtEmpPhone.Text.Trim(),
                Position = txtEmpRole.Text.Trim()
            };
            _bll.Add(emp);
            LoadEmployees();
            ClearInputs();

            MessageBox.Show("Đã thêm nhân viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEmpEdit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEmpCode.Text, out int id)) return;
            var emp = new Employee
            {
                EmployeeID = id,
                EmployeeName = txtEmpFullName.Text.Trim(),
                Phone = txtEmpPhone.Text.Trim(),
                Position = txtEmpRole.Text.Trim()
            };
            _bll.Update(emp);
            LoadEmployees();

            MessageBox.Show("Đã cập nhật thông tin nhân viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEmpDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEmpCode.Text, out int id)) return;

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _bll.Delete(id);
                LoadEmployees();
                ClearInputs();

                MessageBox.Show("Đã xóa nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEmpSearch_Click(object sender, EventArgs e)
        {
            string kw = txtEmpFullName.Text.Trim();

            if (string.IsNullOrEmpty(kw))
            {
                // Nếu ô tìm trống thì load lại toàn bộ danh sách
                LoadEmployees();
            }
            else
            {
                dgvEmpList.DataSource = _bll.Search(kw);
                MessageBox.Show("Đã tìm kiếm xong!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvEmpList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpList.CurrentRow == null) return;
            var emp = dgvEmpList.CurrentRow.DataBoundItem as Employee;
            if (emp != null)
            {
                txtEmpCode.Text = emp.EmployeeID.ToString();
                txtEmpFullName.Text = emp.EmployeeName;
                txtEmpPhone.Text = emp.Phone;
                txtEmpRole.Text = emp.Position;
            }
        }
    }
}



