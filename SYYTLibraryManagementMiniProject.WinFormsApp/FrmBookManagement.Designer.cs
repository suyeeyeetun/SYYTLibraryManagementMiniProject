namespace SYYTLibraryManagementMiniProject.WinFormsApp
{
    partial class FrmBookManagement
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
            managementDgv = new DataGridView();
            colEdit = new DataGridViewButtonColumn();
            colDelete = new DataGridViewButtonColumn();
            colBookId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colCreateDateTime = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtQuantity = new TextBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtCategory = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)managementDgv).BeginInit();
            SuspendLayout();
            // 
            // managementDgv
            // 
            managementDgv.AllowUserToAddRows = false;
            managementDgv.AllowUserToDeleteRows = false;
            managementDgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            managementDgv.Columns.AddRange(new DataGridViewColumn[] { colEdit, colDelete, colBookId, colTitle, colAuthor, colCategory, colQuantity, colCreateDateTime });
            managementDgv.Dock = DockStyle.Bottom;
            managementDgv.Location = new Point(0, 267);
            managementDgv.Name = "managementDgv";
            managementDgv.ReadOnly = true;
            managementDgv.Size = new Size(841, 198);
            managementDgv.TabIndex = 0;
            managementDgv.CellContentClick += managementDataGridView_CellContentClick;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            // 
            // colDelete
            // 
            colDelete.HeaderText = "Delete";
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Text = "Delete";
            colDelete.UseColumnTextForButtonValue = true;
            // 
            // colBookId
            // 
            colBookId.DataPropertyName = "BookId";
            colBookId.HeaderText = "Book ID";
            colBookId.Name = "colBookId";
            colBookId.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.DataPropertyName = "Title";
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.DataPropertyName = "Author";
            colAuthor.HeaderText = "Author";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.DataPropertyName = "Category";
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colCreateDateTime
            // 
            colCreateDateTime.DataPropertyName = "CreateDateTime";
            colCreateDateTime.HeaderText = "Create DateTime";
            colCreateDateTime.Name = "colCreateDateTime";
            colCreateDateTime.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 19);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 1;
            label1.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 59);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Author";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 98);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 3;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(118, 137);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 4;
            label4.Text = "Quantity";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(192, 129);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(319, 23);
            txtQuantity.TabIndex = 5;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(192, 11);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(319, 23);
            txtTitle.TabIndex = 6;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(192, 51);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(319, 23);
            txtAuthor.TabIndex = 7;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(192, 90);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(319, 23);
            txtCategory.TabIndex = 8;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.DarkGray;
            btnCancel.Location = new Point(342, 175);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 45);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Teal;
            btnSave.Location = new Point(434, 175);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(77, 45);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // FrmBookManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(841, 465);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtCategory);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(txtQuantity);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(managementDgv);
            Name = "FrmBookManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book Management";
            Load += FrmBookManagement_Load;
            ((System.ComponentModel.ISupportInitialize)managementDgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView managementDgv;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtQuantity;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private Button btnCancel;
        private Button btnSave;
        private DataGridViewButtonColumn colEdit;
        private DataGridViewButtonColumn colDelete;
        private DataGridViewTextBoxColumn colBookId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colCreateDateTime;
    }
}