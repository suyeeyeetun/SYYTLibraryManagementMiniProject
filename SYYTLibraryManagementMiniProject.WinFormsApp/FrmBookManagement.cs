using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SYYTLibraryManagementMiniProject.Database.AppDbContextModels;

namespace SYYTLibraryManagementMiniProject.WinFormsApp
{
    public partial class FrmBookManagement : Form
    {
        private readonly AppDbContext db = new AppDbContext();
        private int editId = 0;
        public FrmBookManagement()
        {
            InitializeComponent();
            managementDgv.AutoGenerateColumns = false;
        }

        private void BindData()
        {
            var books = db.TblBookManagements
                .Where(x => x.DeleteFlag == false)
                .OrderByDescending(x => x.BookId)
                .ToList();
            managementDgv.DataSource = books;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void ClearControl()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtQuantity.Clear();
            txtTitle.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editId == 0)
            {
                Save();
            }
            else Edit();
            BindData();
            ClearControl();
        }

        private void Save()
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = txtCategory.Text.Trim();
            int qty = Convert.ToInt32(txtQuantity.Text.Trim());
            TblBookManagement tblBookManagement = new TblBookManagement
            {
                CreateDateTime = DateTime.Now,
                DeleteFlag = false,
                Title = title,
                Author = author,
                Category = category,
                Quantity = qty
            };
            db.TblBookManagements.Add(tblBookManagement);
            int result = db.SaveChanges();
            string message = result > 0 ? "Saving Successful." : "Saving Failed";
            MessageBox.Show(message);
        }

        private void Edit()
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = txtCategory.Text.Trim();
            int qty = Convert.ToInt32(txtQuantity.Text.Trim());
            var item = db.TblBookManagements
                    .Where(x => x.DeleteFlag == false)
                    .FirstOrDefault(x => x.BookId == editId);
            item.Title = title;
            item.Author = author;
            item.Category = category;
            item.Quantity = qty;
            item.ModifiedDateTime = DateTime.Now;
            int result = db.SaveChanges();
            string message = result > 0 ? "Updating Successful." : "Updating Failed";
            MessageBox.Show(message);
        }

        private void managementDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == 0)
            {
                string value = managementDgv.Rows[e.RowIndex].Cells["colBookId"].Value.ToString();
                int id = Convert.ToInt32(value);
                var item = db.TblBookManagements
                    .Where(x => x.DeleteFlag == false)
                    .FirstOrDefault(x => x.BookId == id);
                if (item is null)
                {
                    MessageBox.Show("No data found");
                    BindData();
                    return;
                }
                txtTitle.Text = item.Title;
                txtAuthor.Text = item.Author;
                txtCategory.Text = item.Category;
                txtQuantity.Text =item.Quantity.ToString();
                editId = item.BookId;
                
            }
            else if (e.ColumnIndex == 1)
            {
                string value = managementDgv.Rows[e.RowIndex].Cells["colBookId"].Value.ToString();
                int id = Convert.ToInt32(value);
                var item = db.TblBookManagements
                    .Where(x => x.DeleteFlag == false)
                    .FirstOrDefault(x => x.BookId == id);
                var check = MessageBox.Show("Are you sure to delete?", "",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (check == DialogResult.No) return;
                else
                {
                    item.DeleteFlag = true;
                    int result = db.SaveChanges();
                    string message = result > 0 ? "Deleting Successful" : "Deleting Failed.";
                    MessageBox.Show(message);
                }
                BindData();
            }
        }

        private void FrmBookManagement_Load(object sender, EventArgs e)
        {
            BindData();
        }
    }
}
