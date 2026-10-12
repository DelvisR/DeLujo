using Caja.Controles;

namespace Caja.Interfaces
{
    partial class TiposBilleteMenudo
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
            this.BilleteMenudoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.BilleteMenudoGridControl = new Caja.Controles.CajaGridControl();
            this.BilleteMenudoGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colTipo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoTipoBilleteMenudoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colValor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoTipoBilleteMenudoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // BilleteMenudoBindingSource
            // 
            this.BilleteMenudoBindingSource.DataSource = typeof(CajaComun.Datos.TipoBilleteMenudo);
            // 
            // BilleteMenudoGridControl
            // 
            this.BilleteMenudoGridControl.DataSource = this.BilleteMenudoBindingSource;
            this.BilleteMenudoGridControl.DContext = null;
            this.BilleteMenudoGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BilleteMenudoGridControl.Location = new System.Drawing.Point(0, 0);
            this.BilleteMenudoGridControl.MainView = this.BilleteMenudoGridView;
            this.BilleteMenudoGridControl.MostrarBotonEliminarEnViews = "BilleteMenudoGridView";
            this.BilleteMenudoGridControl.Name = "BilleteMenudoGridControl";
            this.BilleteMenudoGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1,
            this.repositoryItemLookUpEdit2,
            this.repositoryItemSpinEdit1});
            this.BilleteMenudoGridControl.ShowOnlyPredefinedDetails = true;
            this.BilleteMenudoGridControl.Size = new System.Drawing.Size(1114, 477);
            this.BilleteMenudoGridControl.TabIndex = 1;
            this.BilleteMenudoGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.BilleteMenudoGridView});
            // 
            // BilleteMenudoGridView
            // 
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.Empty.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.BilleteMenudoGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.BilleteMenudoGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.BilleteMenudoGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.BilleteMenudoGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.BilleteMenudoGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.BilleteMenudoGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.BilleteMenudoGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.BilleteMenudoGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.BilleteMenudoGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.BilleteMenudoGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.BilleteMenudoGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.GroupRow.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.BilleteMenudoGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.BilleteMenudoGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.BilleteMenudoGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.BilleteMenudoGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.BilleteMenudoGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.BilleteMenudoGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.BilleteMenudoGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.BilleteMenudoGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.BilleteMenudoGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.BilleteMenudoGridView.Appearance.Preview.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.BilleteMenudoGridView.Appearance.Preview.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.Preview.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.BilleteMenudoGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.BilleteMenudoGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.BilleteMenudoGridView.Appearance.Row.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.Row.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.Row.Options.UseForeColor = true;
            this.BilleteMenudoGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.BilleteMenudoGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.BilleteMenudoGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.BilleteMenudoGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.BilleteMenudoGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.BilleteMenudoGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.BilleteMenudoGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.BilleteMenudoGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNombre,
            this.colAbreviatura,
            this.colTipo,
            this.colValor,
            this.colEstadoRegistro});
            this.BilleteMenudoGridView.GridControl = this.BilleteMenudoGridControl;
            this.BilleteMenudoGridView.Name = "BilleteMenudoGridView";
            this.BilleteMenudoGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.BilleteMenudoGridView.OptionsCustomization.AllowGroup = false;
            this.BilleteMenudoGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.BilleteMenudoGridView.OptionsDetail.EnableMasterViewMode = false;
            this.BilleteMenudoGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.BilleteMenudoGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.BilleteMenudoGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.BilleteMenudoGridView.OptionsView.EnableAppearanceOddRow = true;
            this.BilleteMenudoGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.BilleteMenudoGridView.OptionsView.RowAutoHeight = true;
            this.BilleteMenudoGridView.OptionsView.ShowGroupPanel = false;
            this.BilleteMenudoGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.BMgridView_InitNewRow);
            this.BilleteMenudoGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.BMgridView_ValidateRow);
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Identificación larga del Billete o Menudo";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 0;
            this.colNombre.Width = 491;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 30;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colAbreviatura
            // 
            this.colAbreviatura.ColumnEdit = this.repositoryItemTextEdit2;
            this.colAbreviatura.FieldName = "Abreviatura";
            this.colAbreviatura.MaxWidth = 250;
            this.colAbreviatura.Name = "colAbreviatura";
            this.colAbreviatura.ToolTip = "Abreviatura";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 1;
            this.colAbreviatura.Width = 250;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 5;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colTipo
            // 
            this.colTipo.Caption = "Tipo";
            this.colTipo.ColumnEdit = this.repositoryItemLookUpEdit2;
            this.colTipo.FieldName = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.OptionsColumn.FixedWidth = true;
            this.colTipo.Visible = true;
            this.colTipo.VisibleIndex = 2;
            this.colTipo.Width = 127;
            // 
            // repositoryItemLookUpEdit2
            // 
            this.repositoryItemLookUpEdit2.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.repositoryItemLookUpEdit2.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit2.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEdit2.BestFitRowCount = 2;
            this.repositoryItemLookUpEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit2.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.repositoryItemLookUpEdit2.DataSource = this.EnumeradoTipoBilleteMenudoBindingSource;
            this.repositoryItemLookUpEdit2.DisplayMember = "Value";
            this.repositoryItemLookUpEdit2.DropDownRows = 2;
            this.repositoryItemLookUpEdit2.Name = "repositoryItemLookUpEdit2";
            this.repositoryItemLookUpEdit2.NullText = "";
            this.repositoryItemLookUpEdit2.PopupSizeable = false;
            this.repositoryItemLookUpEdit2.ShowHeader = false;
            this.repositoryItemLookUpEdit2.ValueMember = "Key";
            // 
            // colValor
            // 
            this.colValor.AppearanceHeader.Options.UseTextOptions = true;
            this.colValor.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colValor.ColumnEdit = this.repositoryItemSpinEdit1;
            this.colValor.FieldName = "Valor";
            this.colValor.Name = "colValor";
            this.colValor.OptionsColumn.FixedWidth = true;
            this.colValor.Visible = true;
            this.colValor.VisibleIndex = 3;
            this.colValor.Width = 158;
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit1.DisplayFormat.FormatString = "0.00";
            this.repositoryItemSpinEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemSpinEdit1.EditFormat.FormatString = "0.00";
            this.repositoryItemSpinEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemSpinEdit1.Mask.BeepOnError = true;
            this.repositoryItemSpinEdit1.Mask.EditMask = "(\\d{1,6})?(\\.\\d{0,2})?";
            this.repositoryItemSpinEdit1.Mask.IgnoreMaskBlank = false;
            this.repositoryItemSpinEdit1.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemSpinEdit1.Mask.ShowPlaceHolders = false;
            this.repositoryItemSpinEdit1.MaxLength = 7;
            this.repositoryItemSpinEdit1.MaxValue = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.AppearanceCell.Options.UseTextOptions = true;
            this.colEstadoRegistro.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstadoRegistro.AppearanceHeader.Options.UseTextOptions = true;
            this.colEstadoRegistro.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 150;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.AllowSize = false;
            this.colEstadoRegistro.ToolTip = "Estado del Billete o Moneda";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 4;
            this.colEstadoRegistro.Width = 119;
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
            this.repositoryItemLookUpEdit1.PopupFormMinSize = new System.Drawing.Size(100, 0);
            this.repositoryItemLookUpEdit1.PopupSizeable = false;
            this.repositoryItemLookUpEdit1.ShowHeader = false;
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // TiposBilleteMenudo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 477);
            this.Controls.Add(this.BilleteMenudoGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TiposBilleteMenudo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Billetes / Menudo";
            this.Load += new System.EventHandler(this.BilleteMenudo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMenudoGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoTipoBilleteMenudoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource BilleteMenudoBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private CajaGridControl BilleteMenudoGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView BilleteMenudoGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private System.Windows.Forms.BindingSource EnumeradoTipoBilleteMenudoBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colTipo;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colValor;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
    }
}