namespace MiniSupermarket.UI
{
    partial class EmployeeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblEmpFullName = new System.Windows.Forms.Label();
            this.lblEmpCode = new System.Windows.Forms.Label();
            this.lblEmpPhone = new System.Windows.Forms.Label();
            this.lblEmpRole = new System.Windows.Forms.Label();
            this.txtEmpCode = new System.Windows.Forms.TextBox();
            this.txtEmpFullName = new System.Windows.Forms.TextBox();
            this.txtEmpPhone = new System.Windows.Forms.TextBox();
            this.txtEmpRole = new System.Windows.Forms.TextBox();
            this.dgvEmpList = new System.Windows.Forms.DataGridView();
            this.btnEmpAdd = new System.Windows.Forms.Button();
            this.btnEmpEdit = new System.Windows.Forms.Button();
            this.btnEmpDelete = new System.Windows.Forms.Button();
            this.btnEmpSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEmpFullName
            // 
            this.lblEmpFullName.AutoSize = true;
            this.lblEmpFullName.Location = new System.Drawing.Point(625, 39);
            this.lblEmpFullName.Name = "lblEmpFullName";
            this.lblEmpFullName.Size = new System.Drawing.Size(91, 16);
            this.lblEmpFullName.TabIndex = 0;
            this.lblEmpFullName.Text = "Tên nhân viên";
            // 
            // lblEmpCode
            // 
            this.lblEmpCode.AutoSize = true;
            this.lblEmpCode.Location = new System.Drawing.Point(99, 36);
            this.lblEmpCode.Name = "lblEmpCode";
            this.lblEmpCode.Size = new System.Drawing.Size(86, 16);
            this.lblEmpCode.TabIndex = 1;
            this.lblEmpCode.Text = "Mã nhân viên";
            // 
            // lblEmpPhone
            // 
            this.lblEmpPhone.AutoSize = true;
            this.lblEmpPhone.Location = new System.Drawing.Point(100, 87);
            this.lblEmpPhone.Name = "lblEmpPhone";
            this.lblEmpPhone.Size = new System.Drawing.Size(85, 16);
            this.lblEmpPhone.TabIndex = 2;
            this.lblEmpPhone.Text = "Số điện thoại";
            // 
            // lblEmpRole
            // 
            this.lblEmpRole.AutoSize = true;
            this.lblEmpRole.Location = new System.Drawing.Point(625, 93);
            this.lblEmpRole.Name = "lblEmpRole";
            this.lblEmpRole.Size = new System.Drawing.Size(54, 16);
            this.lblEmpRole.TabIndex = 3;
            this.lblEmpRole.Text = "Chức vụ";
            // 
            // txtEmpCode
            // 
            this.txtEmpCode.Location = new System.Drawing.Point(230, 33);
            this.txtEmpCode.Name = "txtEmpCode";
            this.txtEmpCode.ReadOnly = true;
            this.txtEmpCode.Size = new System.Drawing.Size(100, 22);
            this.txtEmpCode.TabIndex = 4;
            // 
            // txtEmpFullName
            // 
            this.txtEmpFullName.Location = new System.Drawing.Point(771, 39);
            this.txtEmpFullName.Name = "txtEmpFullName";
            this.txtEmpFullName.Size = new System.Drawing.Size(161, 22);
            this.txtEmpFullName.TabIndex = 5;
            // 
            // txtEmpPhone
            // 
            this.txtEmpPhone.Location = new System.Drawing.Point(230, 87);
            this.txtEmpPhone.Name = "txtEmpPhone";
            this.txtEmpPhone.Size = new System.Drawing.Size(161, 22);
            this.txtEmpPhone.TabIndex = 6;
            // 
            // txtEmpRole
            // 
            this.txtEmpRole.Location = new System.Drawing.Point(771, 93);
            this.txtEmpRole.Name = "txtEmpRole";
            this.txtEmpRole.Size = new System.Drawing.Size(161, 22);
            this.txtEmpRole.TabIndex = 7;
            // 
            // dgvEmpList
            // 
            this.dgvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpList.Location = new System.Drawing.Point(102, 164);
            this.dgvEmpList.Name = "dgvEmpList";
            this.dgvEmpList.RowHeadersWidth = 51;
            this.dgvEmpList.RowTemplate.Height = 24;
            this.dgvEmpList.Size = new System.Drawing.Size(867, 179);
            this.dgvEmpList.TabIndex = 8;
            this.dgvEmpList.SelectionChanged += new System.EventHandler(this.dgvEmpList_SelectionChanged);
            // 
            // btnEmpAdd
            // 
            this.btnEmpAdd.Location = new System.Drawing.Point(110, 395);
            this.btnEmpAdd.Name = "btnEmpAdd";
            this.btnEmpAdd.Size = new System.Drawing.Size(75, 23);
            this.btnEmpAdd.TabIndex = 9;
            this.btnEmpAdd.Text = "Thêm";
            this.btnEmpAdd.UseVisualStyleBackColor = true;
            this.btnEmpAdd.Click += new System.EventHandler(this.btnEmpAdd_Click);
            // 
            // btnEmpEdit
            // 
            this.btnEmpEdit.Location = new System.Drawing.Point(269, 395);
            this.btnEmpEdit.Name = "btnEmpEdit";
            this.btnEmpEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEmpEdit.TabIndex = 10;
            this.btnEmpEdit.Text = "Sửa";
            this.btnEmpEdit.UseVisualStyleBackColor = true;
            this.btnEmpEdit.Click += new System.EventHandler(this.btnEmpEdit_Click);
            // 
            // btnEmpDelete
            // 
            this.btnEmpDelete.Location = new System.Drawing.Point(438, 395);
            this.btnEmpDelete.Name = "btnEmpDelete";
            this.btnEmpDelete.Size = new System.Drawing.Size(75, 23);
            this.btnEmpDelete.TabIndex = 11;
            this.btnEmpDelete.Text = "Xóa";
            this.btnEmpDelete.UseVisualStyleBackColor = true;
            this.btnEmpDelete.Click += new System.EventHandler(this.btnEmpDelete_Click);
            // 
            // btnEmpSearch
            // 
            this.btnEmpSearch.Location = new System.Drawing.Point(617, 395);
            this.btnEmpSearch.Name = "btnEmpSearch";
            this.btnEmpSearch.Size = new System.Drawing.Size(75, 23);
            this.btnEmpSearch.TabIndex = 12;
            this.btnEmpSearch.Text = "Tìm kiếm";
            this.btnEmpSearch.UseVisualStyleBackColor = true;
            this.btnEmpSearch.Click += new System.EventHandler(this.btnEmpSearch_Click);
            // 
            // EmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 540);
            this.Controls.Add(this.btnEmpSearch);
            this.Controls.Add(this.btnEmpDelete);
            this.Controls.Add(this.btnEmpEdit);
            this.Controls.Add(this.btnEmpAdd);
            this.Controls.Add(this.dgvEmpList);
            this.Controls.Add(this.txtEmpRole);
            this.Controls.Add(this.txtEmpPhone);
            this.Controls.Add(this.txtEmpFullName);
            this.Controls.Add(this.txtEmpCode);
            this.Controls.Add(this.lblEmpRole);
            this.Controls.Add(this.lblEmpPhone);
            this.Controls.Add(this.lblEmpCode);
            this.Controls.Add(this.lblEmpFullName);
            this.Name = "EmployeeForm";
            this.Text = "Quản lý nhân viên";
            this.Load += new System.EventHandler(this.EmployeeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEmpFullName;
        private System.Windows.Forms.Label lblEmpCode;
        private System.Windows.Forms.Label lblEmpPhone;
        private System.Windows.Forms.Label lblEmpRole;
        private System.Windows.Forms.TextBox txtEmpCode;
        private System.Windows.Forms.TextBox txtEmpFullName;
        private System.Windows.Forms.TextBox txtEmpPhone;
        private System.Windows.Forms.TextBox txtEmpRole;
        private System.Windows.Forms.DataGridView dgvEmpList;
        private System.Windows.Forms.Button btnEmpAdd;
        private System.Windows.Forms.Button btnEmpEdit;
        private System.Windows.Forms.Button btnEmpDelete;
        private System.Windows.Forms.Button btnEmpSearch;
    }
}
