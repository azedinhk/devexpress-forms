namespace Demo
{
    partial class InvoiceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InvoiceForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.textNumber = new DevExpress.XtraEditors.TextEdit();
            this.dateInvoice = new DevExpress.XtraEditors.DateEdit();
            this.lookCustomer = new DevExpress.XtraEditors.LookUpEdit();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProduct = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryProduct = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryQuantity = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.repositoryPrice = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.btnAddLine = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteLine = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutCustomer = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutAddLine = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutDeleteLine = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutSave = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutPrint = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInvoice.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInvoice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookCustomer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutAddLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDeleteLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.textNumber);
            this.layoutControl1.Controls.Add(this.dateInvoice);
            this.layoutControl1.Controls.Add(this.lookCustomer);
            this.layoutControl1.Controls.Add(this.gridControl1);
            this.layoutControl1.Controls.Add(this.btnAddLine);
            this.layoutControl1.Controls.Add(this.btnDeleteLine);
            this.layoutControl1.Controls.Add(this.btnSave);
            this.layoutControl1.Controls.Add(this.btnPrint);
            resources.ApplyResources(this.layoutControl1, "layoutControl1");
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            // 
            // textNumber
            // 
            resources.ApplyResources(this.textNumber, "textNumber");
            this.textNumber.EnterMoveNextControl = true;
            this.textNumber.Name = "textNumber";
            this.textNumber.StyleController = this.layoutControl1;
            // 
            // dateInvoice
            // 
            resources.ApplyResources(this.dateInvoice, "dateInvoice");
            this.dateInvoice.EnterMoveNextControl = true;
            this.dateInvoice.Name = "dateInvoice";
            this.dateInvoice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateInvoice.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateInvoice.StyleController = this.layoutControl1;
            // 
            // lookCustomer
            // 
            resources.ApplyResources(this.lookCustomer, "lookCustomer");
            this.lookCustomer.EnterMoveNextControl = true;
            this.lookCustomer.Name = "lookCustomer";
            this.lookCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookCustomer.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "")});
            this.lookCustomer.Properties.DisplayMember = "Name";
            this.lookCustomer.Properties.NullText = "";
            this.lookCustomer.Properties.NullValuePrompt = resources.GetString("lookCustomer.Properties.NullValuePrompt");
            this.lookCustomer.Properties.ShowHeader = false;
            this.lookCustomer.Properties.ValueMember = "Code";
            this.lookCustomer.StyleController = this.layoutControl1;
            // 
            // gridControl1
            // 
            resources.ApplyResources(this.gridControl1, "gridControl1");
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryProduct,
            this.repositoryQuantity,
            this.repositoryPrice});
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.ProcessGridKey += new System.Windows.Forms.KeyEventHandler(this.gridControl1_ProcessGridKey);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProduct,
            this.colQuantity,
            this.colPrice,
            this.colAmount});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsNavigation.EnterMoveNextColumn = true;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.InvalidRowException += new DevExpress.XtraGrid.Views.Base.InvalidRowExceptionEventHandler(this.gridView1_InvalidRowException);
            this.gridView1.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            this.gridView1.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            this.gridView1.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.gridView1_ValidatingEditor);
            // 
            // colProduct
            // 
            resources.ApplyResources(this.colProduct, "colProduct");
            this.colProduct.ColumnEdit = this.repositoryProduct;
            this.colProduct.FieldName = "Product";
            this.colProduct.Name = "colProduct";
            // 
            // colQuantity
            // 
            resources.ApplyResources(this.colQuantity, "colQuantity");
            this.colQuantity.ColumnEdit = this.repositoryQuantity;
            this.colQuantity.DisplayFormat.FormatString = "#,0.###";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.Name = "colQuantity";
            // 
            // colPrice
            // 
            resources.ApplyResources(this.colPrice, "colPrice");
            this.colPrice.ColumnEdit = this.repositoryPrice;
            this.colPrice.DisplayFormat.FormatString = "n2";
            this.colPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrice.FieldName = "Price";
            this.colPrice.Name = "colPrice";
            // 
            // colAmount
            // 
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.DisplayFormat.FormatString = "n2";
            this.colAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAmount.FieldName = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.OptionsColumn.AllowEdit = false;
            this.colAmount.OptionsColumn.AllowFocus = false;
            this.colAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", "{0:n2}")});
            this.colAmount.UnboundExpression = "Round([Quantity] * [Price], 2)";
            this.colAmount.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            // 
            // repositoryProduct
            // 
            this.repositoryProduct.AutoHeight = false;
            this.repositoryProduct.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryProduct.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "")});
            this.repositoryProduct.DisplayMember = "Name";
            this.repositoryProduct.Name = "repositoryProduct";
            this.repositoryProduct.NullText = "";
            this.repositoryProduct.ShowHeader = false;
            this.repositoryProduct.ValueMember = "Code";
            // 
            // repositoryQuantity
            // 
            this.repositoryQuantity.AutoHeight = false;
            this.repositoryQuantity.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryQuantity.MaxValue = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.repositoryQuantity.Name = "repositoryQuantity";
            // 
            // repositoryPrice
            // 
            this.repositoryPrice.AutoHeight = false;
            this.repositoryPrice.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryPrice.MaxValue = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.repositoryPrice.Name = "repositoryPrice";
            // 
            // btnAddLine
            // 
            resources.ApplyResources(this.btnAddLine, "btnAddLine");
            this.btnAddLine.ImageOptions.ImageUri.Uri = "Add";
            this.btnAddLine.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.StyleController = this.layoutControl1;
            this.btnAddLine.Click += new System.EventHandler(this.btnAddLine_Click);
            // 
            // btnDeleteLine
            // 
            resources.ApplyResources(this.btnDeleteLine, "btnDeleteLine");
            this.btnDeleteLine.CausesValidation = false;
            this.btnDeleteLine.ImageOptions.ImageUri.Uri = "Delete";
            this.btnDeleteLine.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnDeleteLine.Name = "btnDeleteLine";
            this.btnDeleteLine.StyleController = this.layoutControl1;
            this.btnDeleteLine.Click += new System.EventHandler(this.btnDeleteLine_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ImageOptions.ImageUri.Uri = "Save";
            this.btnSave.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.StyleController = this.layoutControl1;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.layoutNumber,
            this.layoutDate,
            this.layoutCustomer,
            this.layoutGrid,
            this.layoutAddLine,
            this.layoutDeleteLine,
            this.layoutSave,
            this.layoutPrint});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(800, 500);
            this.Root.TextVisible = false;
            // 
            // layoutNumber
            // 
            resources.ApplyResources(this.layoutNumber, "layoutNumber");
            this.layoutNumber.Control = this.textNumber;
            this.layoutNumber.Location = new System.Drawing.Point(0, 0);
            this.layoutNumber.Name = "layoutNumber";
            this.layoutNumber.Size = new System.Drawing.Size(190, 24);
            this.layoutNumber.TextSize = new System.Drawing.Size(46, 13);
            // 
            // layoutDate
            // 
            resources.ApplyResources(this.layoutDate, "layoutDate");
            this.layoutDate.Control = this.dateInvoice;
            this.layoutDate.Location = new System.Drawing.Point(190, 0);
            this.layoutDate.Name = "layoutDate";
            this.layoutDate.Size = new System.Drawing.Size(190, 24);
            this.layoutDate.TextSize = new System.Drawing.Size(46, 13);
            // 
            // layoutCustomer
            // 
            resources.ApplyResources(this.layoutCustomer, "layoutCustomer");
            this.layoutCustomer.Control = this.lookCustomer;
            this.layoutCustomer.Location = new System.Drawing.Point(380, 0);
            this.layoutCustomer.Name = "layoutCustomer";
            this.layoutCustomer.Size = new System.Drawing.Size(400, 24);
            this.layoutCustomer.TextSize = new System.Drawing.Size(46, 13);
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
            // layoutAddLine
            // 
            this.layoutAddLine.Control = this.btnAddLine;
            this.layoutAddLine.Location = new System.Drawing.Point(0, 454);
            this.layoutAddLine.Name = "layoutAddLine";
            this.layoutAddLine.Size = new System.Drawing.Size(195, 26);
            this.layoutAddLine.TextSize = new System.Drawing.Size(0, 0);
            this.layoutAddLine.TextVisible = false;
            // 
            // layoutDeleteLine
            // 
            this.layoutDeleteLine.Control = this.btnDeleteLine;
            this.layoutDeleteLine.Location = new System.Drawing.Point(195, 454);
            this.layoutDeleteLine.Name = "layoutDeleteLine";
            this.layoutDeleteLine.Size = new System.Drawing.Size(195, 26);
            this.layoutDeleteLine.TextSize = new System.Drawing.Size(0, 0);
            this.layoutDeleteLine.TextVisible = false;
            // 
            // layoutSave
            // 
            this.layoutSave.Control = this.btnSave;
            this.layoutSave.Location = new System.Drawing.Point(390, 454);
            this.layoutSave.Name = "layoutSave";
            this.layoutSave.Size = new System.Drawing.Size(195, 26);
            this.layoutSave.TextSize = new System.Drawing.Size(0, 0);
            this.layoutSave.TextVisible = false;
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
            // InvoiceForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.KeyPreview = true;
            this.Name = "InvoiceForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.InvoiceForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.InvoiceForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInvoice.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateInvoice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookCustomer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutAddLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDeleteLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.TextEdit textNumber;
        private DevExpress.XtraEditors.DateEdit dateInvoice;
        private DevExpress.XtraEditors.LookUpEdit lookCustomer;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colProduct;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colAmount;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryProduct;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryQuantity;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryPrice;
        private DevExpress.XtraEditors.SimpleButton btnAddLine;
        private DevExpress.XtraEditors.SimpleButton btnDeleteLine;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutNumber;
        private DevExpress.XtraLayout.LayoutControlItem layoutDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutCustomer;
        private DevExpress.XtraLayout.LayoutControlItem layoutGrid;
        private DevExpress.XtraLayout.LayoutControlItem layoutAddLine;
        private DevExpress.XtraLayout.LayoutControlItem layoutDeleteLine;
        private DevExpress.XtraLayout.LayoutControlItem layoutSave;
        private DevExpress.XtraLayout.LayoutControlItem layoutPrint;
    }
}
