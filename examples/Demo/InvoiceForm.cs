using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Demo
{
    // Edits an Invoice in memory. Saving is up to whoever handles SaveRequested
    public partial class InvoiceForm : XtraForm
    {
        private readonly ComponentResourceManager texts = new ComponentResourceManager(typeof(InvoiceForm));
        private Invoice invoice = new Invoice();

        public InvoiceForm()
        {
            InitializeComponent();
            Invoice = invoice;
        }

        public event EventHandler SaveRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object Customers
        {
            get { return lookCustomer.Properties.DataSource; }
            set { lookCustomer.Properties.DataSource = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object Products
        {
            get { return repositoryProduct.DataSource; }
            set { repositoryProduct.DataSource = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Invoice Invoice
        {
            get { return invoice; }
            set
            {
                invoice = value;
                textNumber.EditValue = value.Number;
                dateInvoice.DateTime = value.Date;
                lookCustomer.EditValue = value.Customer;
                gridControl1.DataSource = value.Lines;
            }
        }

        private void Warn(string key)
        {
            XtraMessageBox.Show(this, texts.GetString(key), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool CommitLine()
        {
            return gridView1.PostEditor() && gridView1.UpdateCurrentRow();
        }

        private void AddLine()
        {
            if (!CommitLine()) return;
            gridControl1.Focus();
            gridView1.AddNewRow();
            gridView1.FocusedColumn = colProduct;
            gridView1.ShowEditor();
        }

        private void DeleteLine()
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                gridView1.CancelUpdateCurrentRow();
                return;
            }
            if (XtraMessageBox.Show(this, texts.GetString("Message.Delete"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                gridView1.DeleteRow(gridView1.FocusedRowHandle);
        }

        private void Save()
        {
            if (!CommitLine()) return;
            if (lookCustomer.EditValue == null) { Warn("Message.Customer"); lookCustomer.Focus(); return; }
            if (invoice.Lines.Count == 0) { Warn("Message.NoLine"); return; }
            invoice.Number = textNumber.Text;
            invoice.Date = dateInvoice.DateTime.Date;
            invoice.Customer = (string)lookCustomer.EditValue;
            if (SaveRequested != null) SaveRequested(this, EventArgs.Empty);
        }

        // Enter on the price of the last line adds a line
        private void gridControl1_ProcessGridKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || gridView1.FocusedColumn != colPrice) return;
            if (!CommitLine()) { e.Handled = true; return; }
            if (gridView1.FocusedRowHandle < gridView1.DataRowCount - 1) return;
            AddLine();
            e.Handled = true;
        }

        private void gridView1_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (e.Column != colProduct) return;
            Product product = repositoryProduct.GetDataSourceRowByKeyValue(e.Value) as Product;
            if (product != null) gridView1.SetRowCellValue(e.RowHandle, colPrice, product.Price);
        }

        private void gridView1_ValidatingEditor(object sender, BaseContainerValidateEditorEventArgs e)
        {
            if (gridView1.FocusedColumn != colQuantity || Convert.ToDecimal(e.Value) > 0) return;
            e.Valid = false;
            e.ErrorText = texts.GetString("Message.Quantity");
        }

        private void gridView1_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            if (!string.IsNullOrEmpty((string)gridView1.GetRowCellValue(e.RowHandle, colProduct))) return;
            e.Valid = false;
            gridView1.SetColumnError(colProduct, texts.GetString("Message.Product"));
        }

        private void gridView1_InvalidRowException(object sender, InvalidRowExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.NoAction;
        }

        private void btnAddLine_Click(object sender, EventArgs e) { AddLine(); }

        private void btnDeleteLine_Click(object sender, EventArgs e) { DeleteLine(); }

        private void btnSave_Click(object sender, EventArgs e) { Save(); }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (CommitLine()) gridControl1.ShowRibbonPrintPreview();
        }

        // An unfinished line fails validation, which would keep the window open
        private void InvoiceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            gridView1.CancelUpdateCurrentRow();
            e.Cancel = false;
        }

        private void InvoiceForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5) Save();
            else if (e.KeyCode == Keys.Insert) AddLine();
            else if (e.KeyData == (Keys.Control | Keys.Delete)) DeleteLine();
            else return;
            e.Handled = true;
        }
    }
}
