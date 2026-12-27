namespace Demo
{
    partial class PriceListForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PriceListForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.spreadsheet1 = new DevExpress.XtraSpreadsheet.SpreadsheetControl();
            this.btnOpen = new DevExpress.XtraEditors.SimpleButton();
            this.btnSaveAs = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.btnApply = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutSheet = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutOpen = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutSaveAs = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutPrint = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutApply = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSheet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSaveAs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutApply)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.spreadsheet1);
            this.layoutControl1.Controls.Add(this.btnOpen);
            this.layoutControl1.Controls.Add(this.btnSaveAs);
            this.layoutControl1.Controls.Add(this.btnPrint);
            this.layoutControl1.Controls.Add(this.btnApply);
            resources.ApplyResources(this.layoutControl1, "layoutControl1");
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            // 
            // spreadsheet1
            // 
            resources.ApplyResources(this.spreadsheet1, "spreadsheet1");
            this.spreadsheet1.Name = "spreadsheet1";
            this.spreadsheet1.Options.Behavior.CreateNew = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.Open = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.Save = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.SaveAs = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.Worksheet.Delete = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.Worksheet.Insert = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.Options.Behavior.Worksheet.Rename = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            this.spreadsheet1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.spreadsheet1.ProtectionWarning += new System.ComponentModel.HandledEventHandler(this.spreadsheet1_ProtectionWarning);
            this.spreadsheet1.Options.TabSelector.Visibility = DevExpress.XtraSpreadsheet.SpreadsheetElementVisibility.Hidden;
            // 
            // btnOpen
            // 
            resources.ApplyResources(this.btnOpen, "btnOpen");
            this.btnOpen.CausesValidation = false;
            this.btnOpen.ImageOptions.ImageUri.Uri = "Open";
            this.btnOpen.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.StyleController = this.layoutControl1;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnSaveAs
            // 
            resources.ApplyResources(this.btnSaveAs, "btnSaveAs");
            this.btnSaveAs.ImageOptions.ImageUri.Uri = "SaveAs";
            this.btnSaveAs.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.StyleController = this.layoutControl1;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ImageOptions.ImageUri.Uri = "Preview";
            this.btnPrint.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.StyleController = this.layoutControl1;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnApply
            // 
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.ImageOptions.ImageUri.Uri = "Apply";
            this.btnApply.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnApply.Name = "btnApply";
            this.btnApply.StyleController = this.layoutControl1;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutSheet,
            this.layoutOpen,
            this.layoutSaveAs,
            this.layoutPrint,
            this.layoutApply});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(800, 500);
            this.Root.TextVisible = false;
            // 
            // layoutSheet
            // 
            this.layoutSheet.Control = this.spreadsheet1;
            this.layoutSheet.Location = new System.Drawing.Point(0, 0);
            this.layoutSheet.Name = "layoutSheet";
            this.layoutSheet.Size = new System.Drawing.Size(780, 454);
            this.layoutSheet.TextSize = new System.Drawing.Size(0, 0);
            this.layoutSheet.TextVisible = false;
            // 
            // layoutOpen
            // 
            this.layoutOpen.Control = this.btnOpen;
            this.layoutOpen.Location = new System.Drawing.Point(0, 454);
            this.layoutOpen.Name = "layoutOpen";
            this.layoutOpen.Size = new System.Drawing.Size(195, 26);
            this.layoutOpen.TextSize = new System.Drawing.Size(0, 0);
            this.layoutOpen.TextVisible = false;
            // 
            // layoutSaveAs
            // 
            this.layoutSaveAs.Control = this.btnSaveAs;
            this.layoutSaveAs.Location = new System.Drawing.Point(195, 454);
            this.layoutSaveAs.Name = "layoutSaveAs";
            this.layoutSaveAs.Size = new System.Drawing.Size(195, 26);
            this.layoutSaveAs.TextSize = new System.Drawing.Size(0, 0);
            this.layoutSaveAs.TextVisible = false;
            // 
            // layoutPrint
            // 
            this.layoutPrint.Control = this.btnPrint;
            this.layoutPrint.Location = new System.Drawing.Point(390, 454);
            this.layoutPrint.Name = "layoutPrint";
            this.layoutPrint.Size = new System.Drawing.Size(195, 26);
            this.layoutPrint.TextSize = new System.Drawing.Size(0, 0);
            this.layoutPrint.TextVisible = false;
            // 
            // layoutApply
            // 
            this.layoutApply.Control = this.btnApply;
            this.layoutApply.Location = new System.Drawing.Point(585, 454);
            this.layoutApply.Name = "layoutApply";
            this.layoutApply.Size = new System.Drawing.Size(195, 26);
            this.layoutApply.TextSize = new System.Drawing.Size(0, 0);
            this.layoutApply.TextVisible = false;
            // 
            // PriceListForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "PriceListForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PriceListForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSheet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSaveAs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutApply)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraSpreadsheet.SpreadsheetControl spreadsheet1;
        private DevExpress.XtraEditors.SimpleButton btnOpen;
        private DevExpress.XtraEditors.SimpleButton btnSaveAs;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnApply;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutSheet;
        private DevExpress.XtraLayout.LayoutControlItem layoutOpen;
        private DevExpress.XtraLayout.LayoutControlItem layoutSaveAs;
        private DevExpress.XtraLayout.LayoutControlItem layoutPrint;
        private DevExpress.XtraLayout.LayoutControlItem layoutApply;
    }
}
