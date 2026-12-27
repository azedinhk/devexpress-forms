using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.Spreadsheet;
using DevExpress.XtraEditors;
using DevExpress.XtraSpreadsheet;

namespace Demo
{
    // Edits prices in a sheet. Only price and discount can be changed; storing them is up to whoever handles ApplyRequested
    public partial class PriceListForm : XtraForm
    {
        private const int CodeColumn = 0, NameColumn = 1, PriceColumn = 2, DiscountColumn = 3, NetColumn = 4;
        private readonly ComponentResourceManager texts = new ComponentResourceManager(typeof(PriceListForm));
        private IList<PriceLine> lines = new List<PriceLine>();

        public PriceListForm()
        {
            InitializeComponent();
            FillSheet();
        }

        public event EventHandler ApplyRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<PriceLine> Lines
        {
            get { return lines; }
            set
            {
                lines = value;
                FillSheet();
            }
        }

        private Worksheet Page { get { return spreadsheet1.Document.Worksheets[0]; } }

        private void FillSheet()
        {
            spreadsheet1.CreateNewDocument();
            IWorkbook workbook = spreadsheet1.Document;
            workbook.BeginUpdate();
            try
            {
                string[] headers = { "Column.Code", "Column.Name", "Column.Price", "Column.Discount", "Column.Net" };
                for (int c = 0; c < headers.Length; c++) Page.Cells[0, c].Value = texts.GetString(headers[c]);
                Page.Range["A1:E1"].Font.Bold = true;
                Page.FreezeRows(0);
                for (int i = 0; i < lines.Count; i++)
                {
                    Page.Cells[i + 1, CodeColumn].NumberFormat = "@";
                    Page.Cells[i + 1, CodeColumn].Value = lines[i].Code;
                    Page.Cells[i + 1, NameColumn].Value = lines[i].Name;
                    Page.Cells[i + 1, PriceColumn].Value = (double)lines[i].Price;
                    Page.Cells[i + 1, DiscountColumn].Value = (double)lines[i].Discount;
                    Page.Cells[i + 1, NetColumn].FormulaInvariant = string.Format("=ROUND(C{0}*(1-D{0}/100),2)", i + 2);
                }
                if (lines.Count > 0) FormatLines();
                Page.Columns.AutoFit(0, NetColumn);
                Page.Protect("", WorksheetProtectionPermissions.Default);
            }
            finally
            {
                workbook.EndUpdate();
            }
            spreadsheet1.Modified = false;
        }

        private void FormatLines()
        {
            int last = lines.Count + 1;                 // Excel numbers rows from 1
            Page.Cells[last, NameColumn].Value = texts.GetString("Column.Average");
            Page.Cells[last, NetColumn].FormulaInvariant = "=AVERAGE(E2:E" + last + ")";
            Page.Range["A" + (last + 1) + ":E" + (last + 1)].Font.Bold = true;
            Page.Range["C2:C" + last].NumberFormat = "#,##0.00";
            Page.Range["D2:D" + last].NumberFormat = "General";
            Page.Range["E2:E" + (last + 1)].NumberFormat = "#,##0.00";

            CellRange editable = Page.Range["C2:D" + last];
            editable.Protection.Locked = false;
            editable.FillColor = System.Drawing.Color.LightYellow;
            DataValidation price = Page.DataValidations.Add(Page.Range["C2:C" + last], DataValidationType.Decimal, DataValidationOperator.GreaterThanOrEqual, 0);
            price.ErrorTitle = Text;
            price.ErrorMessage = texts.GetString("Message.Price");
            DataValidation discount = Page.DataValidations.Add(Page.Range["D2:D" + last], DataValidationType.Decimal, DataValidationOperator.Between, 0, 100);
            discount.ErrorTitle = Text;
            discount.ErrorMessage = texts.GetString("Message.Discount");
        }

        // CloseCellEditor also returns false when no cell is being edited
        private bool CommitCell()
        {
            return !spreadsheet1.IsCellEditorActive || spreadsheet1.CloseCellEditor(CellEditorEnterValueMode.Default);
        }

        // The cell rules only watch typing, so every value is checked again here
        private bool ReadSheet(out List<PriceLine> result)
        {
            result = new List<PriceLine>();
            if (!CommitCell()) return false;
            for (int i = 0; i < lines.Count; i++)
            {
                CellValue price = Page.Cells[i + 1, PriceColumn].Value, discount = Page.Cells[i + 1, DiscountColumn].Value;
                if (!price.IsNumeric || price.NumericValue < 0) return Refuse(i, PriceColumn, "Message.Price");
                if (!discount.IsEmpty && (!discount.IsNumeric || discount.NumericValue < 0 || discount.NumericValue > 100)) return Refuse(i, DiscountColumn, "Message.Discount");
                result.Add(new PriceLine { Code = lines[i].Code, Name = lines[i].Name, Price = (decimal)price.NumericValue, Discount = discount.IsEmpty ? 0 : (decimal)discount.NumericValue });
            }
            return true;
        }

        private bool Refuse(int line, int column, string message)
        {
            spreadsheet1.SelectedCell = Page.Range.FromLTRB(column, line + 1, column, line + 1);
            Page.ScrollTo(Math.Max(1, line - 5), 0);     // keep some lines visible above it
            Warn(texts.GetString(message));
            spreadsheet1.Focus();
            return false;
        }

        private void Warn(string message)
        {
            XtraMessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool Apply()
        {
            List<PriceLine> result;
            if (!ReadSheet(out result)) return false;
            for (int i = 0; i < result.Count; i++)
            {
                lines[i].Price = result[i].Price;
                lines[i].Discount = result[i].Discount;
            }
            spreadsheet1.Modified = false;
            if (ApplyRequested != null) ApplyRequested(this, EventArgs.Empty);
            return true;
        }

        // Takes only the prices from the file, by code; the layout and the locks stay ours
        public void OpenFile(string path)
        {
            Dictionary<string, PriceLine> found = null;
            using (SpreadsheetControl file = new SpreadsheetControl())
            {
                bool damaged = false;
                file.InvalidFormatException += (s, e) => damaged = true;
                try
                {
                    file.LoadDocument(path);
                    if (!damaged) found = ReadFile(file.Document.Worksheets[0]);
                }
                catch (Exception ex)
                {
                    Warn(ex.Message);
                    return;
                }
            }
            if (found == null)
            {
                Warn(texts.GetString("Message.File"));
                return;
            }
            int read = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                PriceLine line;
                if (!found.TryGetValue(lines[i].Code, out line)) continue;
                Page.Cells[i + 1, PriceColumn].Value = (double)line.Price;
                Page.Cells[i + 1, DiscountColumn].Value = (double)line.Discount;
                read++;
            }
            XtraMessageBox.Show(this, string.Format(texts.GetString("Message.Loaded"), read, found.Count - read), Text);
        }

        private static Dictionary<string, PriceLine> ReadFile(Worksheet page)
        {
            Dictionary<string, PriceLine> found = new Dictionary<string, PriceLine>();
            for (int r = 1; r <= page.GetUsedRange().BottomRowIndex; r++)
            {
                string code = page.Cells[r, CodeColumn].Value.ToString();
                CellValue price = page.Cells[r, PriceColumn].Value, discount = page.Cells[r, DiscountColumn].Value;
                if (code == "" || !price.IsNumeric) continue;
                found[code] = new PriceLine { Code = code, Price = (decimal)price.NumericValue, Discount = discount.IsNumeric ? (decimal)discount.NumericValue : 0 };
            }
            return found.Count == 0 ? null : found;
        }

        // Saving a copy is not applying: Modified keeps its value
        public void SaveFile(string path)
        {
            if (!CommitCell()) return;
            bool modified = spreadsheet1.Modified;
            try
            {
                spreadsheet1.SaveDocument(path, DocumentFormat.Xlsx);
            }
            catch (Exception ex)
            {
                Warn(ex.Message);
            }
            spreadsheet1.Modified = modified;
        }

        // The built-in message is in English and mentions a ribbon that this form doesn't have
        private void spreadsheet1_ProtectionWarning(object sender, HandledEventArgs e)
        {
            e.Handled = true;
            Warn(texts.GetString("Message.Locked"));
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (XtraOpenFileDialog dialog = new XtraOpenFileDialog { Filter = "Excel (*.xlsx;*.xls)|*.xlsx;*.xls" })
                if (dialog.ShowDialog(this) == DialogResult.OK) OpenFile(dialog.FileName);
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            using (XtraSaveFileDialog dialog = new XtraSaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = Text })
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveFile(dialog.FileName);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (CommitCell()) spreadsheet1.ShowRibbonPrintPreview();
        }

        private void btnApply_Click(object sender, EventArgs e) { Apply(); }

        private void PriceListForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!spreadsheet1.Modified && !spreadsheet1.IsCellEditorActive) return;
            DialogResult answer = XtraMessageBox.Show(this, texts.GetString("Message.Unsaved"), Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            e.Cancel = answer == DialogResult.Cancel || (answer == DialogResult.Yes && !Apply());
        }
    }
}
