namespace SYYTLibraryManagementMiniProject.WinFormsApp
{
    partial class FrmBorrowBook
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            colEdit = new DataGridViewButtonColumn();
            colBorrowId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colBookId = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtBookId = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            lblReturn = new Label();
            txtReturn = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colEdit, colBorrowId, colName, colBookId, colStatus });
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 234);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(602, 177);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            // 
            // colBorrowId
            // 
            colBorrowId.DataPropertyName = "BorrowId";
            colBorrowId.HeaderText = "Borrow Id";
            colBorrowId.Name = "colBorrowId";
            colBorrowId.ReadOnly = true;
            colBorrowId.Resizable = DataGridViewTriState.True;
            colBorrowId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colName
            // 
            colName.DataPropertyName = "BorrowerName";
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colBookId
            // 
            colBookId.DataPropertyName = "BookId";
            colBookId.HeaderText = "Book Id";
            colBookId.Name = "colBookId";
            colBookId.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 38);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 1;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 78);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 2;
            label2.Text = "Book Id";
            // 
            // txtName
            // 
            txtName.Location = new Point(181, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(326, 23);
            txtName.TabIndex = 3;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(181, 70);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(326, 23);
            txtBookId.TabIndex = 4;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(340, 168);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(77, 41);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 192, 192);
            btnSave.Location = new Point(432, 168);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 41);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblReturn
            // 
            lblReturn.AutoSize = true;
            lblReturn.Location = new Point(65, 120);
            lblReturn.Name = "lblReturn";
            lblReturn.Size = new Size(69, 15);
            lblReturn.TabIndex = 7;
            lblReturn.Text = "Return Date";
            lblReturn.Visible = false;
            // 
            // txtReturn
            // 
            txtReturn.Location = new Point(181, 112);
            txtReturn.Name = "txtReturn";
            txtReturn.Size = new Size(326, 23);
            txtReturn.TabIndex = 8;
            txtReturn.Visible = false;
            // 
            // FrmBorrowBook
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(602, 411);
            Controls.Add(txtReturn);
            Controls.Add(lblReturn);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtBookId);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "FrmBorrowBook";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Borrow Book";
            Load += FrmBorrowBook_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private TextBox txtName;
        private TextBox txtBookId;
        private Button btnCancel;
        private Button btnSave;
        private DataGridViewButtonColumn colEdit;
        private DataGridViewTextBoxColumn colBorrowId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBookId;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblReturn;
        private TextBox txtReturn;
    }
}