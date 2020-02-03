using Caja.Controles;

namespace Caja.Interfaces
{
    partial class Cajas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.CajasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CajasGridControl = new Caja.Controles.CajaGridControl();
            this.CajasGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNoCaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.AreaRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.areaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colNombreVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colImprimeVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colValeDetallado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImpresoraVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ImpresoraRepositoryItemComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.colPorcientoPropina = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PropinaRepositoryItemSpinEdit = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colSobreGiraInventario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridPermiteLlevar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImprimirAntesDeCobrar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteCobrarMultimonedaEnVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.CajaContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ActivarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DesactivarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.colAbrirCajonAutomatico = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.CajasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PropinaRepositoryItemSpinEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.CajaContextMenuStrip.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // CajasBindingSource
            // 
            this.CajasBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            this.CajasBindingSource.ListChanged += new System.ComponentModel.ListChangedEventHandler(this.CajasBindingSource_ListChanged);
            // 
            // CajasGridControl
            // 
            this.CajasGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CajasGridControl.DataSource = this.CajasBindingSource;
            this.CajasGridControl.DContext = null;
            this.CajasGridControl.Location = new System.Drawing.Point(12, 12);
            this.CajasGridControl.MainView = this.CajasGridView;
            this.CajasGridControl.MaximumSize = new System.Drawing.Size(0, 350);
            this.CajasGridControl.MostrarBotonEliminarEnViews = "CajasGridView";
            this.CajasGridControl.Name = "CajasGridControl";
            this.CajasGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1,
            this.repositoryItemSpinEdit1,
            this.ImpresoraRepositoryItemComboBox,
            this.AreaRepositoryItemLookUpEdit,
            this.PropinaRepositoryItemSpinEdit});
            this.CajasGridControl.ShowOnlyPredefinedDetails = true;
            this.CajasGridControl.Size = new System.Drawing.Size(1281, 350);
            this.CajasGridControl.TabIndex = 1;
            this.CajasGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.CajasGridView});
            // 
            // CajasGridView
            // 
            this.CajasGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.CajasGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.CajasGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CajasGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CajasGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.CajasGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.CajasGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.CajasGridView.Appearance.Empty.Options.UseBackColor = true;
            this.CajasGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CajasGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CajasGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.CajasGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.CajasGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.CajasGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CajasGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.CajasGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.CajasGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.CajasGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.CajasGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.CajasGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.CajasGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.CajasGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CajasGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.CajasGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.CajasGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.CajasGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CajasGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.CajasGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.CajasGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.CajasGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.CajasGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.CajasGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CajasGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.CajasGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.CajasGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.CajasGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.CajasGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CajasGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.CajasGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.CajasGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.CajasGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CajasGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.GroupRow.Options.UseFont = true;
            this.CajasGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.CajasGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.CajasGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.CajasGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CajasGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.CajasGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.CajasGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.CajasGridView.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.CajasGridView.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.CajasGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.CajasGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.CajasGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.CajasGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.CajasGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CajasGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CajasGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.CajasGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.CajasGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.CajasGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.CajasGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.CajasGridView.Appearance.Preview.Options.UseBackColor = true;
            this.CajasGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.CajasGridView.Appearance.Preview.Options.UseFont = true;
            this.CajasGridView.Appearance.Preview.Options.UseForeColor = true;
            this.CajasGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CajasGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CajasGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.CajasGridView.Appearance.Row.Options.UseBackColor = true;
            this.CajasGridView.Appearance.Row.Options.UseFont = true;
            this.CajasGridView.Appearance.Row.Options.UseForeColor = true;
            this.CajasGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CajasGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.CajasGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.CajasGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.CajasGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.CajasGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.CajasGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.CajasGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.CajasGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CajasGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.CajasGridView.ColumnPanelRowHeight = 50;
            this.CajasGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoCaja,
            this.colDescripcion,
            this.colArea,
            this.colNombreVale,
            this.colImprimeVale,
            this.colValeDetallado,
            this.colImpresoraVale,
            this.colPorcientoPropina,
            this.colSobreGiraInventario,
            this.gridPermiteLlevar,
            this.colImprimirAntesDeCobrar,
            this.colImporteCobrarMultimonedaEnVale,
            this.colAbrirCajonAutomatico,
            this.colEstadoRegistro});
            this.CajasGridView.GridControl = this.CajasGridControl;
            this.CajasGridView.Name = "CajasGridView";
            this.CajasGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.CajasGridView.OptionsCustomization.AllowGroup = false;
            this.CajasGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.CajasGridView.OptionsDetail.EnableMasterViewMode = false;
            this.CajasGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.CajasGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.CajasGridView.OptionsView.ColumnAutoWidth = false;
            this.CajasGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.CajasGridView.OptionsView.EnableAppearanceOddRow = true;
            this.CajasGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.CajasGridView.OptionsView.RowAutoHeight = true;
            this.CajasGridView.OptionsView.ShowGroupPanel = false;
            this.CajasGridView.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.CajasGridView_PopupMenuShowing);
            this.CajasGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.CajaGridView_InitNewRow);
            this.CajasGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.CajaGridView_ValidateRow);
            this.CajasGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.CajasGridView_RowUpdated);
            this.CajasGridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.CajasGridView_ValidatingEditor);
            // 
            // colNoCaja
            // 
            this.colNoCaja.AppearanceHeader.Options.UseTextOptions = true;
            this.colNoCaja.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colNoCaja.Caption = "No Caja";
            this.colNoCaja.ColumnEdit = this.repositoryItemSpinEdit1;
            this.colNoCaja.FieldName = "NoCaja";
            this.colNoCaja.Name = "colNoCaja";
            this.colNoCaja.OptionsColumn.FixedWidth = true;
            this.colNoCaja.ToolTip = "No. de la Caja";
            this.colNoCaja.Visible = true;
            this.colNoCaja.VisibleIndex = 0;
            this.colNoCaja.Width = 100;
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit1.IsFloatValue = false;
            this.repositoryItemSpinEdit1.Mask.EditMask = "N00";
            this.repositoryItemSpinEdit1.MaxValue = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // colDescripcion
            // 
            this.colDescripcion.AppearanceHeader.Options.UseTextOptions = true;
            this.colDescripcion.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.ColumnEdit = this.repositoryItemTextEdit1;
            this.colDescripcion.FieldName = "Descripcion";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ToolTip = "Pequeña Descripción del Nombre de la Caja";
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 1;
            this.colDescripcion.Width = 187;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 20;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colArea
            // 
            this.colArea.AppearanceHeader.Options.UseTextOptions = true;
            this.colArea.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colArea.Caption = "Área Ppal";
            this.colArea.ColumnEdit = this.AreaRepositoryItemLookUpEdit;
            this.colArea.FieldName = "AreaId";
            this.colArea.Name = "colArea";
            this.colArea.ToolTip = "Área Principal a la que está asignada dicha caja";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 2;
            this.colArea.Width = 137;
            // 
            // AreaRepositoryItemLookUpEdit
            // 
            this.AreaRepositoryItemLookUpEdit.AutoHeight = false;
            this.AreaRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.AreaRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.AreaRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Nombre Area", 73, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near)});
            this.AreaRepositoryItemLookUpEdit.DataSource = this.areaBindingSource;
            this.AreaRepositoryItemLookUpEdit.DisplayMember = "NombreArea";
            this.AreaRepositoryItemLookUpEdit.Name = "AreaRepositoryItemLookUpEdit";
            this.AreaRepositoryItemLookUpEdit.NullText = "";
            this.AreaRepositoryItemLookUpEdit.ShowHeader = false;
            this.AreaRepositoryItemLookUpEdit.ValueMember = "AreaId";
            // 
            // areaBindingSource
            // 
            this.areaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // colNombreVale
            // 
            this.colNombreVale.AppearanceHeader.Options.UseTextOptions = true;
            this.colNombreVale.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colNombreVale.ColumnEdit = this.repositoryItemTextEdit2;
            this.colNombreVale.FieldName = "NombreVale";
            this.colNombreVale.MaxWidth = 250;
            this.colNombreVale.Name = "colNombreVale";
            this.colNombreVale.ToolTip = "Cómo se identifica el Vale de Venta al crearse. Ej Mesa (Mesa 1, Mesa 2), Vale (V" +
    "ale 1, Vale 2, etc)";
            this.colNombreVale.Visible = true;
            this.colNombreVale.VisibleIndex = 3;
            this.colNombreVale.Width = 110;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 15;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colImprimeVale
            // 
            this.colImprimeVale.AppearanceHeader.Options.UseTextOptions = true;
            this.colImprimeVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImprimeVale.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colImprimeVale.Caption = "Imprime Vale";
            this.colImprimeVale.FieldName = "ImprimeVale";
            this.colImprimeVale.Name = "colImprimeVale";
            this.colImprimeVale.OptionsColumn.FixedWidth = true;
            this.colImprimeVale.ToolTip = "Si por Defecto en esta Caja se imprime el Vale que se le da al cliente";
            this.colImprimeVale.Visible = true;
            this.colImprimeVale.VisibleIndex = 4;
            this.colImprimeVale.Width = 88;
            // 
            // colValeDetallado
            // 
            this.colValeDetallado.AppearanceHeader.Options.UseTextOptions = true;
            this.colValeDetallado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colValeDetallado.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colValeDetallado.Caption = "Vale Detallado";
            this.colValeDetallado.FieldName = "ValeDetallado";
            this.colValeDetallado.Name = "colValeDetallado";
            this.colValeDetallado.OptionsColumn.FixedWidth = true;
            this.colValeDetallado.ToolTip = "Si desea detallar todas las operaciones que se van haciendo en el vale de venta";
            this.colValeDetallado.Visible = true;
            this.colValeDetallado.VisibleIndex = 5;
            this.colValeDetallado.Width = 97;
            // 
            // colImpresoraVale
            // 
            this.colImpresoraVale.AppearanceHeader.Options.UseTextOptions = true;
            this.colImpresoraVale.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colImpresoraVale.Caption = "Impresora Vale";
            this.colImpresoraVale.ColumnEdit = this.ImpresoraRepositoryItemComboBox;
            this.colImpresoraVale.FieldName = "ImpresoraVale";
            this.colImpresoraVale.Name = "colImpresoraVale";
            this.colImpresoraVale.ToolTip = "Cúal es la impresora predeterminada para imprimir el Vale de Venta";
            this.colImpresoraVale.Visible = true;
            this.colImpresoraVale.VisibleIndex = 6;
            this.colImpresoraVale.Width = 149;
            // 
            // ImpresoraRepositoryItemComboBox
            // 
            this.ImpresoraRepositoryItemComboBox.AutoHeight = false;
            this.ImpresoraRepositoryItemComboBox.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ImpresoraRepositoryItemComboBox.MaxLength = 50;
            this.ImpresoraRepositoryItemComboBox.Name = "ImpresoraRepositoryItemComboBox";
            // 
            // colPorcientoPropina
            // 
            this.colPorcientoPropina.AppearanceHeader.Options.UseTextOptions = true;
            this.colPorcientoPropina.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPorcientoPropina.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPorcientoPropina.Caption = "% Propina";
            this.colPorcientoPropina.ColumnEdit = this.PropinaRepositoryItemSpinEdit;
            this.colPorcientoPropina.FieldName = "PorcientoPropina";
            this.colPorcientoPropina.Name = "colPorcientoPropina";
            this.colPorcientoPropina.ToolTip = "Porciento de Propina que se le aplica al vale de venta";
            this.colPorcientoPropina.Visible = true;
            this.colPorcientoPropina.VisibleIndex = 7;
            this.colPorcientoPropina.Width = 105;
            // 
            // PropinaRepositoryItemSpinEdit
            // 
            this.PropinaRepositoryItemSpinEdit.AutoHeight = false;
            this.PropinaRepositoryItemSpinEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.PropinaRepositoryItemSpinEdit.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.PropinaRepositoryItemSpinEdit.Name = "PropinaRepositoryItemSpinEdit";
            // 
            // colSobreGiraInventario
            // 
            this.colSobreGiraInventario.AppearanceHeader.Options.UseTextOptions = true;
            this.colSobreGiraInventario.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSobreGiraInventario.Caption = "Sobregiro";
            this.colSobreGiraInventario.FieldName = "SobreGiraInventario";
            this.colSobreGiraInventario.Name = "colSobreGiraInventario";
            this.colSobreGiraInventario.ToolTip = "¿Se permite vender más productos que los existentes?";
            this.colSobreGiraInventario.Visible = true;
            this.colSobreGiraInventario.VisibleIndex = 8;
            this.colSobreGiraInventario.Width = 97;
            // 
            // gridPermiteLlevar
            // 
            this.gridPermiteLlevar.AppearanceHeader.Options.UseTextOptions = true;
            this.gridPermiteLlevar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridPermiteLlevar.Caption = "Llevar";
            this.gridPermiteLlevar.FieldName = "PermiteLlevar";
            this.gridPermiteLlevar.Name = "gridPermiteLlevar";
            this.gridPermiteLlevar.ToolTip = "Se permite especificar las Cantidades a llevar por el cliente";
            this.gridPermiteLlevar.Visible = true;
            this.gridPermiteLlevar.VisibleIndex = 9;
            this.gridPermiteLlevar.Width = 69;
            // 
            // colImprimirAntesDeCobrar
            // 
            this.colImprimirAntesDeCobrar.AppearanceHeader.Options.UseTextOptions = true;
            this.colImprimirAntesDeCobrar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImprimirAntesDeCobrar.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colImprimirAntesDeCobrar.Caption = "Imprimir Cobrar";
            this.colImprimirAntesDeCobrar.FieldName = "ImprimirAntesDeCobrar";
            this.colImprimirAntesDeCobrar.Name = "colImprimirAntesDeCobrar";
            this.colImprimirAntesDeCobrar.OptionsColumn.FixedWidth = true;
            this.colImprimirAntesDeCobrar.ToolTip = "Si desea limitar que se impriman todas las solicitudes de mercancías antes de Per" +
    "mitir Cobrar";
            this.colImprimirAntesDeCobrar.Visible = true;
            this.colImprimirAntesDeCobrar.VisibleIndex = 10;
            this.colImprimirAntesDeCobrar.Width = 92;
            // 
            // colImporteCobrarMultimonedaEnVale
            // 
            this.colImporteCobrarMultimonedaEnVale.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteCobrarMultimonedaEnVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImporteCobrarMultimonedaEnVale.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colImporteCobrarMultimonedaEnVale.Caption = "Multimoneda En Vale";
            this.colImporteCobrarMultimonedaEnVale.FieldName = "ImporteCobrarMultimonedaEnVale";
            this.colImporteCobrarMultimonedaEnVale.Name = "colImporteCobrarMultimonedaEnVale";
            this.colImporteCobrarMultimonedaEnVale.OptionsColumn.FixedWidth = true;
            this.colImporteCobrarMultimonedaEnVale.ToolTip = "Permite Imprimir el Importe Convertido a Otra Moneda en el Vale del Cliente";
            this.colImporteCobrarMultimonedaEnVale.Visible = true;
            this.colImporteCobrarMultimonedaEnVale.VisibleIndex = 11;
            this.colImporteCobrarMultimonedaEnVale.Width = 127;
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.FixedWidth = true;
            this.colEstadoRegistro.ToolTip = "Estado de la Unidad de Medida";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 13;
            this.colEstadoRegistro.Width = 72;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEdit1.BestFitRowCount = 3;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.repositoryItemLookUpEdit1.DataSource = this.EnumeradoEstadobindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Value";
            this.repositoryItemLookUpEdit1.DropDownRows = 3;
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.PopupFormMinSize = new System.Drawing.Size(70, 0);
            this.repositoryItemLookUpEdit1.PopupSizeable = false;
            this.repositoryItemLookUpEdit1.ShowFooter = false;
            this.repositoryItemLookUpEdit1.ShowHeader = false;
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.CajasGridControl);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1305, 477);
            this.layoutControl1.TabIndex = 2;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1305, 477);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.CajasGridControl;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.FillControlToClientArea = false;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(24, 24);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1285, 457);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.Text = "layoutControlItem1";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextToControlDistance = 0;
            this.layoutControlItem1.TextVisible = false;
            // 
            // CajaContextMenuStrip
            // 
            this.CajaContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ActivarToolStripMenuItem,
            this.DesactivarToolStripMenuItem});
            this.CajaContextMenuStrip.Name = "CajaContextMenuStrip";
            this.CajaContextMenuStrip.Size = new System.Drawing.Size(187, 80);
            this.CajaContextMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CajaContextMenuStrip_ItemClicked);
            // 
            // ActivarToolStripMenuItem
            // 
            this.ActivarToolStripMenuItem.AutoToolTip = true;
            this.ActivarToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActivarToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen;
            this.ActivarToolStripMenuItem.Image = global::Caja.Properties.Resources.Aceptar;
            this.ActivarToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ActivarToolStripMenuItem.Name = "ActivarToolStripMenuItem";
            this.ActivarToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.ActivarToolStripMenuItem.Size = new System.Drawing.Size(186, 38);
            this.ActivarToolStripMenuItem.Tag = "1";
            this.ActivarToolStripMenuItem.Text = "Activar";
            this.ActivarToolStripMenuItem.ToolTipText = "Activar esta Caja Registradora";
            // 
            // DesactivarToolStripMenuItem
            // 
            this.DesactivarToolStripMenuItem.AutoToolTip = true;
            this.DesactivarToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DesactivarToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.DesactivarToolStripMenuItem.Image = global::Caja.Properties.Resources.AceptarGrey;
            this.DesactivarToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.DesactivarToolStripMenuItem.Name = "DesactivarToolStripMenuItem";
            this.DesactivarToolStripMenuItem.Size = new System.Drawing.Size(186, 38);
            this.DesactivarToolStripMenuItem.Tag = "2";
            this.DesactivarToolStripMenuItem.Text = "Desactivar";
            this.DesactivarToolStripMenuItem.ToolTipText = "Desactivar esta Caja Registradora";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 455);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1305, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1290, 17);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "Clic Derecho Mouse Activa/Desactiva Caja";
            // 
            // colAbrirCajonAutomatico
            // 
            this.colAbrirCajonAutomatico.AppearanceCell.Options.UseTextOptions = true;
            this.colAbrirCajonAutomatico.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colAbrirCajonAutomatico.AppearanceHeader.Options.UseTextOptions = true;
            this.colAbrirCajonAutomatico.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colAbrirCajonAutomatico.Caption = "Cajón";
            this.colAbrirCajonAutomatico.FieldName = "AbrirCajonAutomatico";
            this.colAbrirCajonAutomatico.Name = "colAbrirCajonAutomatico";
            this.colAbrirCajonAutomatico.OptionsColumn.FixedWidth = true;
            this.colAbrirCajonAutomatico.ToolTip = "Abre de Forma Automática el Cajón del Dinero al Cobrar o Realizar la Declaración " +
    "de Efectivo";
            this.colAbrirCajonAutomatico.Visible = true;
            this.colAbrirCajonAutomatico.VisibleIndex = 12;
            this.colAbrirCajonAutomatico.Width = 64;
            // 
            // Cajas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1305, 477);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.layoutControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Cajas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cajas Registradoras";
            this.Load += new System.EventHandler(this.Cajas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CajasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PropinaRepositoryItemSpinEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.CajaContextMenuStrip.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource CajasBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private CajaGridControl CajasGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView CajasGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombreVale;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn colNoCaja;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colImprimeVale;
        private DevExpress.XtraGrid.Columns.GridColumn colValeDetallado;
        private DevExpress.XtraGrid.Columns.GridColumn colImpresoraVale;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox ImpresoraRepositoryItemComboBox;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit AreaRepositoryItemLookUpEdit;
        private System.Windows.Forms.BindingSource areaBindingSource;
        private System.Windows.Forms.ContextMenuStrip CajaContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem ActivarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DesactivarToolStripMenuItem;
        private DevExpress.XtraGrid.Columns.GridColumn colPorcientoPropina;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit PropinaRepositoryItemSpinEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colSobreGiraInventario;
        private DevExpress.XtraGrid.Columns.GridColumn gridPermiteLlevar;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private DevExpress.XtraGrid.Columns.GridColumn colImprimirAntesDeCobrar;
        private DevExpress.XtraGrid.Columns.GridColumn colImporteCobrarMultimonedaEnVale;
        private DevExpress.XtraGrid.Columns.GridColumn colAbrirCajonAutomatico;
    }
}