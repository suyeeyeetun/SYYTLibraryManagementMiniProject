namespace SYYTLibraryManagementMiniProject.WinFormsApp
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void bookManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBookManagement frmBookManagement = new FrmBookManagement();
            frmBookManagement.ShowDialog();
        }

        private void borrowBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBorrowBook frmBorrowBook = new FrmBorrowBook();
            frmBorrowBook.ShowDialog();
        }
    }
}
