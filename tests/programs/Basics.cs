using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Data.Filtering;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraPrinting;

class MyWaitForm : DevExpress.XtraWaitForm.WaitForm
{
}

class Base : XtraForm
{
    protected GridControl gridControl1;
    protected GridView gridView1;
    protected GridColumn colQuantity, colPrice;
    protected LookUpEdit lookUpEdit1;
    protected RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
    protected void OpenRecord(object r)
    {
    }
}
