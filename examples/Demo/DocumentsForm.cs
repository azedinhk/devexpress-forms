using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using DevExpress.Pdf;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraPdfViewer;

namespace Demo
{
    // Shows the PDF files it is given. Where the list comes from is up to the caller
    public partial class DocumentsForm : XtraForm
    {
        private readonly ComponentResourceManager texts = new ComponentResourceManager(typeof(DocumentsForm));

        public DocumentsForm()
        {
            InitializeComponent();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<DocumentItem> Documents
        {
            get { return gridDocuments.DataSource as IList<DocumentItem>; }
            set { gridDocuments.DataSource = value; }
        }

        private DocumentItem Current { get { return gridView1.GetFocusedRow() as DocumentItem; } }

        private void gridView1_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e)
        {
            ShowDocument(e.Row as DocumentItem);
        }

        // Problems are written in the status line: a message box at every row would block the arrow keys
        private void ShowDocument(DocumentItem document)
        {
            pdfViewer1.CloseDocument();
            string problem = "";
            if (document != null)
            {
                try
                {
                    pdfViewer1.LoadDocument(document.Path);
                    if (!pdfViewer1.IsDocumentOpened) problem = texts.GetString("Message.Locked");      // wrong password or Cancel: no exception
                }
                catch (Exception ex)
                {
                    problem = ex is FileNotFoundException || ex is DirectoryNotFoundException ? texts.GetString("Message.Missing")
                        : ex is ArgumentException ? texts.GetString("Message.Damaged") : ex.Message;
                }
            }
            ShowStatus(problem);
        }

        private void ShowStatus(string problem)
        {
            bool opened = pdfViewer1.IsDocumentOpened;
            labelStatus.Text = problem != "" || !opened ? problem : string.Format(texts.GetString("Message.Page"), pdfViewer1.CurrentPageNumber, pdfViewer1.PageCount);
            btnPrevious.Enabled = opened && pdfViewer1.CurrentPageNumber > 1;
            btnNext.Enabled = opened && pdfViewer1.CurrentPageNumber < pdfViewer1.PageCount;
            btnSaveCopy.Enabled = btnPrint.Enabled = searchText.Enabled = opened;
        }

        private void pdfViewer1_CurrentPageChanged(object sender, PdfCurrentPageChangedEventArgs e) { ShowStatus(""); }

        private void pdfViewer1_PasswordRequested(object sender, PdfPasswordRequestedEventArgs e)
        {
            using (TextEdit editor = new TextEdit())
            {
                editor.Properties.UseSystemPasswordChar = true;
                XtraInputBoxArgs box = new XtraInputBoxArgs { Owner = this, Caption = Text, Prompt = texts.GetString("Message.Password"), Editor = editor };
                e.PasswordString = XtraInputBox.Show(box) as string;
            }
        }

        private void FindNext()
        {
            string text = searchText.Text.Trim();
            if (text == "" || !pdfViewer1.IsDocumentOpened) return;
            PdfTextSearchStatus status = pdfViewer1.FindText(text).Status;
            if (status == PdfTextSearchStatus.Finished) status = pdfViewer1.FindText(text).Status;      // end reached: start again
            ShowStatus(status == PdfTextSearchStatus.Found ? "" : string.Format(texts.GetString("Message.NotFound"), text));
        }

        private void searchText_ButtonClick(object sender, ButtonPressedEventArgs e) { FindNext(); }

        private void searchText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = e.SuppressKeyPress = true;
            FindNext();
        }

        private void btnPrevious_Click(object sender, EventArgs e) { pdfViewer1.CurrentPageNumber--; }

        private void btnNext_Click(object sender, EventArgs e) { pdfViewer1.CurrentPageNumber++; }

        private void btnSaveCopy_Click(object sender, EventArgs e)
        {
            using (XtraSaveFileDialog dialog = new XtraSaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = Path.GetFileName(Current.Path) })
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveCopy(dialog.FileName);
        }

        public void SaveCopy(string path)
        {
            try
            {
                File.Copy(Current.Path, path, true);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e) { pdfViewer1.Print(); }      // opens a dialog with a preview
    }
}
