namespace __NAMESPACE__
{
    partial class FormTemplate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTemplate));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.dateFrom = new DevExpress.XtraEditors.DateEdit();
            this.dateTo = new DevExpress.XtraEditors.DateEdit();
            this.lookCategory = new DevExpress.XtraEditors.LookUpEdit();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutFrom = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutTo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutCategory = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutRefresh = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutExcel = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutPrint = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpace1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookCategory.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutRefresh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutExcel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpace1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.dateFrom);
            this.layoutControl1.Controls.Add(this.dateTo);
            this.layoutControl1.Controls.Add(this.lookCategory);
            this.layoutControl1.Controls.Add(this.gridControl1);
            this.layoutControl1.Controls.Add(this.btnRefresh);
            this.layoutControl1.Controls.Add(this.btnExcel);
            this.layoutControl1.Controls.Add(this.btnPrint);
            resources.ApplyResources(this.layoutControl1, "layoutControl1");
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            // 
            // dateFrom
            // 
            resources.ApplyResources(this.dateFrom, "dateFrom");
            this.dateFrom.EnterMoveNextControl = true;
            this.dateFrom.Name = "dateFrom";
            this.dateFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFrom.Properties.DisplayFormat.FormatString = "d";
            this.dateFrom.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateFrom.Properties.EditFormat.FormatString = "d";
            this.dateFrom.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateFrom.Properties.Mask.EditMask = "d";
            this.dateFrom.EditValueChanged += new System.EventHandler(this.Filter_Changed);
            this.dateFrom.StyleController = this.layoutControl1;
            // 
            // dateTo
            // 
            resources.ApplyResources(this.dateTo, "dateTo");
            this.dateTo.EnterMoveNextControl = true;
            this.dateTo.Name = "dateTo";
            this.dateTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateTo.Properties.DisplayFormat.FormatString = "d";
            this.dateTo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateTo.Properties.EditFormat.FormatString = "d";
            this.dateTo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateTo.Properties.Mask.EditMask = "d";
            this.dateTo.EditValueChanged += new System.EventHandler(this.Filter_Changed);
            this.dateTo.StyleController = this.layoutControl1;
            // 
            // lookCategory
            // 
            resources.ApplyResources(this.lookCategory, "lookCategory");
            this.lookCategory.EnterMoveNextControl = true;
            this.lookCategory.Name = "lookCategory";
            this.lookCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)});
            this.lookCategory.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo(resources.GetString("lookCategory.Properties.Columns"), resources.GetString("lookCategory.Properties.Columns1"))});
            this.lookCategory.Properties.DisplayMember = "Name";
            this.lookCategory.Properties.NullText = resources.GetString("lookCategory.Properties.NullText");
            this.lookCategory.Properties.ShowHeader = false;
            this.lookCategory.Properties.ValueMember = "Code";
            this.lookCategory.EditValueChanged += new System.EventHandler(this.Filter_Changed);
            this.lookCategory.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.lookCategory_ButtonClick);
            this.lookCategory.StyleController = this.layoutControl1;
            // 
            // gridControl1
            // 
            resources.ApplyResources(this.gridControl1, "gridControl1");
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.TabStop = false;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCode,
            this.colDate,
            this.colName,
            this.colQuantity,
            this.colAmount});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsBehavior.ReadOnly = true;
            this.gridView1.OptionsFind.AlwaysVisible = true;
            this.gridView1.OptionsNavigation.EnterMoveNextColumn = true;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;
            // 
            // colCode
            // 
            resources.ApplyResources(this.colCode, "colCode");
            this.colCode.FieldName = "Code";
            this.colCode.Name = "colCode";
            // 
            // colDate
            // 
            resources.ApplyResources(this.colDate, "colDate");
            this.colDate.DisplayFormat.FormatString = "d";
            this.colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colDate.FieldName = "Date";
            this.colDate.Name = "colDate";
            // 
            // colName
            // 
            resources.ApplyResources(this.colName, "colName");
            this.colName.FieldName = "Name";
            this.colName.Name = "colName";
            // 
            // colQuantity
            // 
            resources.ApplyResources(this.colQuantity, "colQuantity");
            this.colQuantity.DisplayFormat.FormatString = "#,0.###############";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Quantity", "{0:#,0.###############}")});
            // 
            // colAmount
            // 
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.DisplayFormat.FormatString = "n2";
            this.colAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAmount.FieldName = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", "{0:n2}")});
            // 
            // btnRefresh
            // 
            resources.ApplyResources(this.btnRefresh, "btnRefresh");
            this.btnRefresh.ImageOptions.ImageUri.Uri = "Refresh";
            this.btnRefresh.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.StyleController = this.layoutControl1;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExcel
            // 
            resources.ApplyResources(this.btnExcel, "btnExcel");
            this.btnExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
            this.btnExcel.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.StyleController = this.layoutControl1;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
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
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutFrom,
            this.layoutTo,
            this.layoutCategory,
            this.layoutGrid,
            this.layoutRefresh,
            this.layoutExcel,
            this.layoutPrint,
            this.emptySpace1});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(800, 500);
            this.Root.TextVisible = false;
            // 
            // layoutFrom
            // 
            resources.ApplyResources(this.layoutFrom, "layoutFrom");
            this.layoutFrom.Control = this.dateFrom;
            this.layoutFrom.Location = new System.Drawing.Point(0, 0);
            this.layoutFrom.Name = "layoutFrom";
            this.layoutFrom.Size = new System.Drawing.Size(220, 24);
            this.layoutFrom.TextSize = new System.Drawing.Size(40, 13);
            // 
            // layoutTo
            // 
            resources.ApplyResources(this.layoutTo, "layoutTo");
            this.layoutTo.Control = this.dateTo;
            this.layoutTo.Location = new System.Drawing.Point(220, 0);
            this.layoutTo.Name = "layoutTo";
            this.layoutTo.Size = new System.Drawing.Size(220, 24);
            this.layoutTo.TextSize = new System.Drawing.Size(40, 13);
            // 
            // layoutCategory
            // 
            resources.ApplyResources(this.layoutCategory, "layoutCategory");
            this.layoutCategory.Control = this.lookCategory;
            this.layoutCategory.Location = new System.Drawing.Point(440, 0);
            this.layoutCategory.Name = "layoutCategory";
            this.layoutCategory.Size = new System.Drawing.Size(340, 24);
            this.layoutCategory.TextSize = new System.Drawing.Size(40, 13);
            // 
            // layoutGrid
            // 
            this.layoutGrid.Control = this.gridControl1;
            this.layoutGrid.Location = new System.Drawing.Point(0, 24);
            this.layoutGrid.Name = "layoutGrid";
            this.layoutGrid.Size = new System.Drawing.Size(780, 430);
            this.layoutGrid.TextSize = new System.Drawing.Size(0, 0);
            this.layoutGrid.TextVisible = false;
            // 
            // layoutRefresh
            // 
            this.layoutRefresh.Control = this.btnRefresh;
            this.layoutRefresh.Location = new System.Drawing.Point(0, 454);
            this.layoutRefresh.Name = "layoutRefresh";
            this.layoutRefresh.Size = new System.Drawing.Size(195, 26);
            this.layoutRefresh.TextSize = new System.Drawing.Size(0, 0);
            this.layoutRefresh.TextVisible = false;
            // 
            // layoutExcel
            // 
            this.layoutExcel.Control = this.btnExcel;
            this.layoutExcel.Location = new System.Drawing.Point(390, 454);
            this.layoutExcel.Name = "layoutExcel";
            this.layoutExcel.Size = new System.Drawing.Size(195, 26);
            this.layoutExcel.TextSize = new System.Drawing.Size(0, 0);
            this.layoutExcel.TextVisible = false;
            // 
            // layoutPrint
            // 
            this.layoutPrint.Control = this.btnPrint;
            this.layoutPrint.Location = new System.Drawing.Point(585, 454);
            this.layoutPrint.Name = "layoutPrint";
            this.layoutPrint.Size = new System.Drawing.Size(195, 26);
            this.layoutPrint.TextSize = new System.Drawing.Size(0, 0);
            this.layoutPrint.TextVisible = false;
            // 
            // emptySpace1
            // 
            this.emptySpace1.AllowHotTrack = false;
            this.emptySpace1.Location = new System.Drawing.Point(195, 454);
            this.emptySpace1.Name = "emptySpace1";
            this.emptySpace1.Size = new System.Drawing.Size(195, 26);
            this.emptySpace1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // FormTemplate
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.KeyPreview = true;
            this.Name = "FormTemplate";
            this.Load += new System.EventHandler(this.FormTemplate_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormTemplate_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dateFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookCategory.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutRefresh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutExcel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpace1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.DateEdit dateFrom;
        private DevExpress.XtraEditors.DateEdit dateTo;
        private DevExpress.XtraEditors.LookUpEdit lookCategory;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colCode;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colAmount;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutFrom;
        private DevExpress.XtraLayout.LayoutControlItem layoutTo;
        private DevExpress.XtraLayout.LayoutControlItem layoutCategory;
        private DevExpress.XtraLayout.LayoutControlItem layoutGrid;
        private DevExpress.XtraLayout.LayoutControlItem layoutRefresh;
        private DevExpress.XtraLayout.LayoutControlItem layoutExcel;
        private DevExpress.XtraLayout.LayoutControlItem layoutPrint;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpace1;
    }
}
