namespace Demo
{
    partial class DocumentsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DocumentsForm));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.gridDocuments = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTitle = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pdfViewer1 = new DevExpress.XtraPdfViewer.PdfViewer();
            this.searchText = new DevExpress.XtraEditors.ButtonEdit();
            this.labelStatus = new DevExpress.XtraEditors.LabelControl();
            this.btnPrevious = new DevExpress.XtraEditors.SimpleButton();
            this.btnNext = new DevExpress.XtraEditors.SimpleButton();
            this.btnSaveCopy = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutDocuments = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.layoutSearch = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutViewer = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutPrevious = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutNext = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutSaveCopy = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutPrint = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutStatus = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDocuments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrevious)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSaveCopy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.gridDocuments);
            this.layoutControl1.Controls.Add(this.searchText);
            this.layoutControl1.Controls.Add(this.pdfViewer1);
            this.layoutControl1.Controls.Add(this.btnPrevious);
            this.layoutControl1.Controls.Add(this.btnNext);
            this.layoutControl1.Controls.Add(this.labelStatus);
            this.layoutControl1.Controls.Add(this.btnSaveCopy);
            this.layoutControl1.Controls.Add(this.btnPrint);
            resources.ApplyResources(this.layoutControl1, "layoutControl1");
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            // 
            // gridDocuments
            // 
            resources.ApplyResources(this.gridDocuments, "gridDocuments");
            this.gridDocuments.MainView = this.gridView1;
            this.gridDocuments.Name = "gridDocuments";
            this.gridDocuments.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTitle,
            this.colDate});
            this.gridView1.GridControl = this.gridDocuments;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;
            this.gridView1.FocusedRowObjectChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventHandler(this.gridView1_FocusedRowObjectChanged);
            // 
            // colTitle
            // 
            resources.ApplyResources(this.colTitle, "colTitle");
            this.colTitle.FieldName = "Title";
            this.colTitle.Name = "colTitle";
            this.colTitle.Visible = true;
            this.colTitle.VisibleIndex = 0;
            this.colTitle.Width = 150;
            // 
            // colDate
            // 
            resources.ApplyResources(this.colDate, "colDate");
            this.colDate.FieldName = "Date";
            this.colDate.Name = "colDate";
            this.colDate.Visible = true;
            this.colDate.VisibleIndex = 1;
            this.colDate.Width = 80;
            // 
            // pdfViewer1
            // 
            resources.ApplyResources(this.pdfViewer1, "pdfViewer1");
            this.pdfViewer1.DetachStreamAfterLoadComplete = true;
            this.pdfViewer1.Name = "pdfViewer1";
            this.pdfViewer1.NavigationPaneInitialVisibility = DevExpress.XtraPdfViewer.PdfNavigationPaneVisibility.Hidden;
            this.pdfViewer1.PasswordAttemptsLimit = 3;
            this.pdfViewer1.ReadOnly = true;
            this.pdfViewer1.ZoomMode = DevExpress.XtraPdfViewer.PdfZoomMode.FitToWidth;
            this.pdfViewer1.CurrentPageChanged += new DevExpress.XtraPdfViewer.PdfCurrentPageChangedEventHandler(this.pdfViewer1_CurrentPageChanged);
            this.pdfViewer1.PasswordRequested += new DevExpress.Pdf.PdfPasswordRequestedEventHandler(this.pdfViewer1_PasswordRequested);
            // 
            // searchText
            // 
            resources.ApplyResources(this.searchText, "searchText");
            this.searchText.Name = "searchText";
            this.searchText.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search)});
            this.searchText.StyleController = this.layoutControl1;
            this.searchText.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.searchText_ButtonClick);
            this.searchText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchText_KeyDown);
            // 
            // labelStatus
            // 
            resources.ApplyResources(this.labelStatus, "labelStatus");
            this.labelStatus.Appearance.Options.UseTextOptions = true;
            this.labelStatus.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.labelStatus.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.labelStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.StyleController = this.layoutControl1;
            // 
            // btnPrevious
            // 
            resources.ApplyResources(this.btnPrevious, "btnPrevious");
            this.btnPrevious.Enabled = false;
            this.btnPrevious.ImageOptions.ImageUri.Uri = "MoveUp";
            this.btnPrevious.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.StyleController = this.layoutControl1;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.Enabled = false;
            this.btnNext.ImageOptions.ImageUri.Uri = "MoveDown";
            this.btnNext.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnNext.Name = "btnNext";
            this.btnNext.StyleController = this.layoutControl1;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnSaveCopy
            // 
            resources.ApplyResources(this.btnSaveCopy, "btnSaveCopy");
            this.btnSaveCopy.Enabled = false;
            this.btnSaveCopy.ImageOptions.ImageUri.Uri = "SaveAs";
            this.btnSaveCopy.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnSaveCopy.Name = "btnSaveCopy";
            this.btnSaveCopy.StyleController = this.layoutControl1;
            this.btnSaveCopy.Click += new System.EventHandler(this.btnSaveCopy_Click);
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.Enabled = false;
            this.btnPrint.ImageOptions.ImageUri.Uri = "Print";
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
            this.layoutDocuments,
            this.splitterItem1,
            this.layoutSearch,
            this.layoutViewer,
            this.layoutPrevious,
            this.layoutNext,
            this.layoutSaveCopy,
            this.layoutPrint,
            this.layoutStatus});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(900, 560);
            this.Root.TextVisible = false;
            // 
            // layoutDocuments
            // 
            this.layoutDocuments.Control = this.gridDocuments;
            this.layoutDocuments.Location = new System.Drawing.Point(0, 0);
            this.layoutDocuments.Name = "layoutDocuments";
            this.layoutDocuments.Size = new System.Drawing.Size(250, 514);
            this.layoutDocuments.TextSize = new System.Drawing.Size(0, 0);
            this.layoutDocuments.TextVisible = false;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.Location = new System.Drawing.Point(250, 0);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(10, 514);
            // 
            // layoutSearch
            // 
            resources.ApplyResources(this.layoutSearch, "layoutSearch");
            this.layoutSearch.Control = this.searchText;
            this.layoutSearch.Location = new System.Drawing.Point(260, 0);
            this.layoutSearch.Name = "layoutSearch";
            this.layoutSearch.Size = new System.Drawing.Size(620, 24);
            this.layoutSearch.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            // 
            // layoutViewer
            // 
            this.layoutViewer.Control = this.pdfViewer1;
            this.layoutViewer.Location = new System.Drawing.Point(260, 24);
            this.layoutViewer.Name = "layoutViewer";
            this.layoutViewer.Size = new System.Drawing.Size(620, 490);
            this.layoutViewer.TextSize = new System.Drawing.Size(0, 0);
            this.layoutViewer.TextVisible = false;
            // 
            // layoutPrevious
            // 
            this.layoutPrevious.Control = this.btnPrevious;
            this.layoutPrevious.Location = new System.Drawing.Point(0, 514);
            this.layoutPrevious.Name = "layoutPrevious";
            this.layoutPrevious.Size = new System.Drawing.Size(130, 26);
            this.layoutPrevious.TextSize = new System.Drawing.Size(0, 0);
            this.layoutPrevious.TextVisible = false;
            // 
            // layoutNext
            // 
            this.layoutNext.Control = this.btnNext;
            this.layoutNext.Location = new System.Drawing.Point(130, 514);
            this.layoutNext.Name = "layoutNext";
            this.layoutNext.Size = new System.Drawing.Size(130, 26);
            this.layoutNext.TextSize = new System.Drawing.Size(0, 0);
            this.layoutNext.TextVisible = false;
            // 
            // layoutSaveCopy
            // 
            this.layoutSaveCopy.Control = this.btnSaveCopy;
            this.layoutSaveCopy.Location = new System.Drawing.Point(620, 514);
            this.layoutSaveCopy.Name = "layoutSaveCopy";
            this.layoutSaveCopy.Size = new System.Drawing.Size(130, 26);
            this.layoutSaveCopy.TextSize = new System.Drawing.Size(0, 0);
            this.layoutSaveCopy.TextVisible = false;
            // 
            // layoutPrint
            // 
            this.layoutPrint.Control = this.btnPrint;
            this.layoutPrint.Location = new System.Drawing.Point(750, 514);
            this.layoutPrint.Name = "layoutPrint";
            this.layoutPrint.Size = new System.Drawing.Size(130, 26);
            this.layoutPrint.TextSize = new System.Drawing.Size(0, 0);
            this.layoutPrint.TextVisible = false;
            // 
            // layoutStatus
            // 
            this.layoutStatus.Control = this.labelStatus;
            this.layoutStatus.Location = new System.Drawing.Point(260, 514);
            this.layoutStatus.Name = "layoutStatus";
            this.layoutStatus.Size = new System.Drawing.Size(360, 26);
            this.layoutStatus.TextSize = new System.Drawing.Size(0, 0);
            this.layoutStatus.TextVisible = false;
            // 
            // DocumentsForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "DocumentsForm";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDocuments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDocuments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutViewer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrevious)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutSaveCopy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutStatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraGrid.GridControl gridDocuments;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colTitle;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraPdfViewer.PdfViewer pdfViewer1;
        private DevExpress.XtraEditors.ButtonEdit searchText;
        private DevExpress.XtraEditors.LabelControl labelStatus;
        private DevExpress.XtraEditors.SimpleButton btnPrevious;
        private DevExpress.XtraEditors.SimpleButton btnNext;
        private DevExpress.XtraEditors.SimpleButton btnSaveCopy;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutDocuments;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutSearch;
        private DevExpress.XtraLayout.LayoutControlItem layoutViewer;
        private DevExpress.XtraLayout.LayoutControlItem layoutPrevious;
        private DevExpress.XtraLayout.LayoutControlItem layoutNext;
        private DevExpress.XtraLayout.LayoutControlItem layoutSaveCopy;
        private DevExpress.XtraLayout.LayoutControlItem layoutPrint;
        private DevExpress.XtraLayout.LayoutControlItem layoutStatus;
    }
}
