using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using SYYTLibraryManagementMiniProject.Database.AppDbContextModels;

namespace SYYTLibraryManagementMiniProject.WinFormsApp
{
    public partial class FrmBorrowBook : Form
    {
        private readonly AppDbContext db = new AppDbContext();
        private int editId = 0;

        public FrmBorrowBook()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
        }

        private void FrmBorrowBook_Load(object sender, EventArgs e)
        {
            BindData();
        }



        private void BindData()
        {
            var list = db.TblBorrows
                .OrderByDescending(x => x.BorrowId)
                .ToList();

            dataGridView1.DataSource = list;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void ClearControl()
        {
            txtName.Clear();
            txtBookId.Clear();
            txtName.Focus();
            editId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editId == 0)
                Save();
            else
                Edit();
            lblReturn.Visible = false;
            txtReturn.Visible = false;
            BindData();
            ClearControl();
            

        }

        private void Save()
        {
            string name = txtName.Text.Trim();
            int bookId = Convert.ToInt32(txtBookId.Text.Trim());

            TblBorrow item = new TblBorrow
            {
                BorrowerName = name,
                BookId = bookId,
                Status = "Borrowed",
                IssueDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
            };

            db.TblBorrows.Add(item);
            int result = db.SaveChanges();

            MessageBox.Show(result > 0 ? "Saving Successful." : "Saving Failed.");
            using (var db = new AppDbContext())
            {
                var book = db.TblBookManagements.FirstOrDefault(x => x.BookId == bookId);
                book.Quantity -= 1;

                db.SaveChanges();
            }
        }

        private void Edit()
        {
            
            string name = txtName.Text.Trim();
            int bookId = Convert.ToInt32(txtBookId.Text.Trim());
            DateTime date = Convert.ToDateTime(txtReturn.Text.Trim());

            var item = db.TblBorrows
                .FirstOrDefault(x => x.BorrowId == editId);

            if (item == null)
            {
                MessageBox.Show("No data found.");
                return;
            }

            item.BorrowerName = name;
            item.BookId = bookId;
            item.ReturnDate = date;
            item.Status = "Returned";
            int result = db.SaveChanges();
            MessageBox.Show(result > 0 ? "Updating Successful." : "Updating Failed.");
            using (var db = new AppDbContext())
            {
                var book = db.TblBookManagements.FirstOrDefault(x => x.BookId == bookId);
                book.Quantity += 1;

                db.SaveChanges();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            // EDIT
            if (e.ColumnIndex == 0)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["colBorrowId"].Value);

                var item = db.TblBorrows
                    .FirstOrDefault(x => x.BorrowId == id);

                if (item == null)
                {
                    MessageBox.Show("No data found.");
                    return;
                }

                DateTime returnDate = DateTime.Now;
                txtName.Text = item.BorrowerName;
                txtBookId.Text = item.BookId.ToString();
                lblReturn.Visible = true;
                txtReturn.Visible = true;
                txtReturn.Text = returnDate.ToString();
                

                editId = item.BorrowId;
            }

            
        }
    }
}
