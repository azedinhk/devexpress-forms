using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace __NAMESPACE__
{
    // Shows data, never fetches it: whoever opens the form handles DataRequested and sets DataSource
    public partial class FormTemplate : XtraForm
    {
        private bool ready;

        public FormTemplate()
        {
            InitializeComponent();
            dateFrom.DateTime = new DateTime(DateTime.Today.Year, 1, 1);
            dateTo.DateTime = DateTime.Today;
        }

        public event EventHandler DataRequested;

        public object DataSource
        {
            get { return gridControl1.DataSource; }
            set { gridControl1.DataSource = value; }
        }

        public object Categories
        {
            get { return lookCategory.Properties.DataSource; }
            set { lookCategory.Properties.DataSource = value; }
        }

        public DateTime From { get { return dateFrom.DateTime.Date; } }
        public DateTime To { get { return dateTo.DateTime.Date; } }
        public object Category { get { return lookCategory.EditValue; } }

        private void RequestData()
        {
            if (DataRequested == null) return;
            Cursor.Current = Cursors.WaitCursor;
            Run(() => DataRequested(this, EventArgs.Empty));
            Cursor.Current = Cursors.Default;
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormTemplate_Load(object sender, EventArgs e)
        {
            ready = true;
            RequestData();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (ready) RequestData();
        }

        private void lookCategory_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Clear) lookCategory.EditValue = null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RequestData();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            using (XtraSaveFileDialog dialog = new XtraSaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = Text })
                if (dialog.ShowDialog(this) == DialogResult.OK) Run(() => gridView1.ExportToXlsx(dialog.FileName));
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            gridControl1.ShowRibbonPrintPreview();
        }

        private void FormTemplate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5) RequestData();
            else if (e.KeyCode == Keys.Escape) Close();
        }
    }
}
