using SYYTLibraryManagementMiniProject.ConsoleApp;

BookManagementWithAdoDotNet withAdoDotNet = new BookManagementWithAdoDotNet();
//withAdoDotNet.BookCreate();
//withAdoDotNet.BookRead();
//withAdoDotNet.BookDelete();
//withAdoDotNet.BookUpdate();

BorrowBookWithAdoDotNet borrowBookWithAdoDotNet = new BorrowBookWithAdoDotNet();
//borrowBookWithAdoDotNet.IssueBook();
//borrowBookWithAdoDotNet.BorrowRead();
//borrowBookWithAdoDotNet.ReturnBook();

BookManagementWithDapper bookManagementWithDapper = new BookManagementWithDapper();
//bookManagementWithDapper.BookCreate();
//bookManagementWithDapper.BookRead();
//bookManagementWithDapper.BookUpdate();
//bookManagementWithDapper.BookDelete();

BorrowBookWithDapper borrowBookWithDapper = new BorrowBookWithDapper();
//borrowBookWithDapper.IssueBook();
//borrowBookWithDapper.BorrowRead();
//borrowBookWithDapper.ReturnBook();

BookManagementWithEFCore bookManagementWithEFCore = new BookManagementWithEFCore();
//bookManagementWithEFCore.BookCreate();
//bookManagementWithEFCore.BookRead();
//bookManagementWithEFCore.BookUpdate();
//bookManagementWithEFCore.BookDelete();

BorrowBookWithEFCore borrowBookWithEFCore = new BorrowBookWithEFCore();
//borrowBookWithEFCore.IssueBook();
borrowBookWithEFCore.BorrowRead();
//borrowBookWithEFCore.ReturnBook();