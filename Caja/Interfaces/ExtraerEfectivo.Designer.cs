using Caja.Controles;

namespace Caja.Interfaces
{
    partial class ExtraerEfectivo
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
            this.roundRectShapeForm = new Telerik.WinControls.RoundRectShape(this.components);
            this.ExtraccionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ExtraccionGridControl = new Caja.Controles.CajaGridControl();
            this.ExtraccionEfectivoGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTurnoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCajaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTipoMonedaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoMonedaRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.tipoMonedaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colImporte = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colNota = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colFechaCreado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.CancelarButton = new Telerik.WinControls.UI.RadButton();
            this.roundRectShapeTitle = new Telerik.WinControls.RoundRectShape(this.components);
            this.radTitleBar1 = new Telerik.WinControls.UI.RadTitleBar();
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionEfectivoGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMonedaRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMonedaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // roundRectShapeForm
            // 
            this.roundRectShapeForm.Radius = 10;
            // 
            // ExtraccionBindingSource
            // 
            this.ExtraccionBindingSource.DataSource = typeof(CajaComun.Datos.ExtraccionEfectivo);
            // 
            // ExtraccionGridControl
            // 
            this.ExtraccionGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.ExtraccionGridControl.DataSource = this.ExtraccionBindingSource;
            this.ExtraccionGridControl.DContext = null;
            this.ExtraccionGridControl.Location = new System.Drawing.Point(15, 46);
            this.ExtraccionGridControl.MainView = this.ExtraccionEfectivoGridView;
            this.ExtraccionGridControl.MostrarBotonEliminarEnViews = "ExtraccionEfectivoGridView";
            this.ExtraccionGridControl.MostrarBotonImprimirEnViews = null;
            this.ExtraccionGridControl.Name = "ExtraccionGridControl";
            this.ExtraccionGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemSpinEdit2,
            this.repositoryItemTextEdit3,
            this.TipoMonedaRepositoryItemLookUpEdit});
            this.ExtraccionGridControl.ShowOnlyPredefinedDetails = true;
            this.ExtraccionGridControl.Size = new System.Drawing.Size(773, 375);
            this.ExtraccionGridControl.TabIndex = 0;
            this.ExtraccionGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.ExtraccionEfectivoGridView});
            // 
            // ExtraccionEfectivoGridView
            // 
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.Empty.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.ExtraccionEfectivoGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(158)))), ((int)(((byte)(64)))));
            this.ExtraccionEfectivoGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.ExtraccionEfectivoGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(247)))), ((int)(((byte)(230)))));
            this.ExtraccionEfectivoGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(253)))), ((int)(((byte)(246)))));
            this.ExtraccionEfectivoGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.ExtraccionEfectivoGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.ExtraccionEfectivoGridView.Appearance.Preview.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.Preview.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.Preview.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(247)))), ((int)(((byte)(230)))));
            this.ExtraccionEfectivoGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionEfectivoGridView.Appearance.Row.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.Row.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.Row.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.ExtraccionEfectivoGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(139)))), ((int)(((byte)(41)))));
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(139)))), ((int)(((byte)(41)))));
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.Options.UseBorderColor = true;
            this.ExtraccionEfectivoGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.ExtraccionEfectivoGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.ExtraccionEfectivoGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ExtraccionEfectivoGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.ExtraccionEfectivoGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.AppearancePrint.HeaderPanel.BackColor = System.Drawing.Color.Transparent;
            this.ExtraccionEfectivoGridView.AppearancePrint.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.ExtraccionEfectivoGridView.AppearancePrint.HeaderPanel.Options.UseBackColor = true;
            this.ExtraccionEfectivoGridView.AppearancePrint.HeaderPanel.Options.UseFont = true;
            this.ExtraccionEfectivoGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTurnoId,
            this.colCajaId,
            this.colTipoMonedaId,
            this.colImporte,
            this.colNota,
            this.colFechaCreado});
            this.ExtraccionEfectivoGridView.GridControl = this.ExtraccionGridControl;
            this.ExtraccionEfectivoGridView.GroupPanelText = " ";
            this.ExtraccionEfectivoGridView.Name = "ExtraccionEfectivoGridView";
            this.ExtraccionEfectivoGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.ExtraccionEfectivoGridView.OptionsCustomization.AllowGroup = false;
            this.ExtraccionEfectivoGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.ExtraccionEfectivoGridView.OptionsDetail.EnableMasterViewMode = false;
            this.ExtraccionEfectivoGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.ExtraccionEfectivoGridView.OptionsNavigation.UseTabKey = false;
            this.ExtraccionEfectivoGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.ExtraccionEfectivoGridView.OptionsView.EnableAppearanceOddRow = true;
            this.ExtraccionEfectivoGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.ExtraccionEfectivoGridView.OptionsView.RowAutoHeight = true;
            this.ExtraccionEfectivoGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.ExtraccionEfectivoGridView.OptionsView.ShowGroupPanel = false;
            this.ExtraccionEfectivoGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado, DevExpress.Data.ColumnSortOrder.Descending)});
            this.ExtraccionEfectivoGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.ExtraccionEfectivoGridView_InitNewRow);
            this.ExtraccionEfectivoGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.ExtraccionEfectivoGridView_ValidateRow);
            // 
            // colTurnoId
            // 
            this.colTurnoId.Caption = "gridColumn1";
            this.colTurnoId.FieldName = "TurnoId";
            this.colTurnoId.Name = "colTurnoId";
            // 
            // colCajaId
            // 
            this.colCajaId.FieldName = "CajaId";
            this.colCajaId.Name = "colCajaId";
            // 
            // colTipoMonedaId
            // 
            this.colTipoMonedaId.AppearanceHeader.Options.UseTextOptions = true;
            this.colTipoMonedaId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTipoMonedaId.Caption = "Moneda";
            this.colTipoMonedaId.ColumnEdit = this.TipoMonedaRepositoryItemLookUpEdit;
            this.colTipoMonedaId.FieldName = "TipoMonedaId";
            this.colTipoMonedaId.Name = "colTipoMonedaId";
            this.colTipoMonedaId.OptionsColumn.FixedWidth = true;
            this.colTipoMonedaId.ToolTip = "Tipo de Moneda";
            this.colTipoMonedaId.Visible = true;
            this.colTipoMonedaId.VisibleIndex = 0;
            this.colTipoMonedaId.Width = 106;
            // 
            // TipoMonedaRepositoryItemLookUpEdit
            // 
            this.TipoMonedaRepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.TipoMonedaRepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.TipoMonedaRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.TipoMonedaRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoMonedaRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Abreviatura", "Abreviatura"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Nombre", 47, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near)});
            this.TipoMonedaRepositoryItemLookUpEdit.DataSource = this.tipoMonedaBindingSource;
            this.TipoMonedaRepositoryItemLookUpEdit.DisplayMember = "Abreviatura";
            this.TipoMonedaRepositoryItemLookUpEdit.Name = "TipoMonedaRepositoryItemLookUpEdit";
            this.TipoMonedaRepositoryItemLookUpEdit.NullText = "";
            this.TipoMonedaRepositoryItemLookUpEdit.ShowHeader = false;
            this.TipoMonedaRepositoryItemLookUpEdit.ValueMember = "TipoMonedaId";
            this.TipoMonedaRepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.TipoMonedaRepositoryItemLookUpEdit_EditValueChanged);
            // 
            // tipoMonedaBindingSource
            // 
            this.tipoMonedaBindingSource.DataSource = typeof(CajaComun.Datos.TipoMoneda);
            // 
            // colImporte
            // 
            this.colImporte.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporte.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImporte.Caption = "Importe";
            this.colImporte.ColumnEdit = this.repositoryItemSpinEdit2;
            this.colImporte.DisplayFormat.FormatString = "# ### ##0.00";
            this.colImporte.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporte.FieldName = "Valor";
            this.colImporte.Name = "colImporte";
            this.colImporte.OptionsColumn.FixedWidth = true;
            this.colImporte.ToolTip = "Valor a Extraer";
            this.colImporte.Visible = true;
            this.colImporte.VisibleIndex = 1;
            this.colImporte.Width = 153;
            // 
            // repositoryItemSpinEdit2
            // 
            this.repositoryItemSpinEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit2.DisplayFormat.FormatString = "0.00";
            this.repositoryItemSpinEdit2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemSpinEdit2.EditFormat.FormatString = "0.00";
            this.repositoryItemSpinEdit2.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemSpinEdit2.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.repositoryItemSpinEdit2.Mask.BeepOnError = true;
            this.repositoryItemSpinEdit2.Mask.EditMask = "(\\d{1,7})?(\\.\\d{0,2})?";
            this.repositoryItemSpinEdit2.Mask.IgnoreMaskBlank = false;
            this.repositoryItemSpinEdit2.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemSpinEdit2.Mask.ShowPlaceHolders = false;
            this.repositoryItemSpinEdit2.MaxLength = 11;
            this.repositoryItemSpinEdit2.MaxValue = new decimal(new int[] {
            9000000,
            0,
            0,
            0});
            this.repositoryItemSpinEdit2.Name = "repositoryItemSpinEdit2";
            // 
            // colNota
            // 
            this.colNota.Caption = "Nota";
            this.colNota.ColumnEdit = this.repositoryItemTextEdit3;
            this.colNota.FieldName = "Nota";
            this.colNota.Name = "colNota";
            this.colNota.Visible = true;
            this.colNota.VisibleIndex = 2;
            this.colNota.Width = 400;
            // 
            // repositoryItemTextEdit3
            // 
            this.repositoryItemTextEdit3.MaxLength = 250;
            this.repositoryItemTextEdit3.Name = "repositoryItemTextEdit3";
            // 
            // colFechaCreado
            // 
            this.colFechaCreado.FieldName = "FechaCreado";
            this.colFechaCreado.Name = "colFechaCreado";
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 30;
            // 
            // CancelarButton
            // 
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Image = global::Caja.Properties.Resources.Delete;
            this.CancelarButton.Location = new System.Drawing.Point(666, 436);
            this.CancelarButton.Name = "CancelarButton";
            // 
            // 
            // 
            this.CancelarButton.RootElement.ApplyShapeToControl = true;
            this.CancelarButton.Size = new System.Drawing.Size(122, 40);
            this.CancelarButton.TabIndex = 2;
            this.CancelarButton.Text = "&Cerrar";
            this.CancelarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelarButton.ThemeName = "TelerikMetro";
            this.CancelarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.Delete;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Text = "&Cerrar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CancelarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // roundRectShapeTitle
            // 
            this.roundRectShapeTitle.BottomLeftRounded = false;
            this.roundRectShapeTitle.BottomRightRounded = false;
            // 
            // radTitleBar1
            // 
            this.radTitleBar1.BackColor = System.Drawing.Color.Green;
            this.radTitleBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.radTitleBar1.Location = new System.Drawing.Point(0, 0);
            this.radTitleBar1.Name = "radTitleBar1";
            // 
            // 
            // 
            this.radTitleBar1.RootElement.ApplyShapeToControl = true;
            this.radTitleBar1.RootElement.Shape = this.roundRectShapeTitle;
            this.radTitleBar1.Size = new System.Drawing.Size(800, 35);
            this.radTitleBar1.TabIndex = 26;
            this.radTitleBar1.TabStop = false;
            this.radTitleBar1.Text = "Extracción de Efectivo";
            this.radTitleBar1.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.radTitleBar1.GetChildAt(0))).Text = "Extracción de Efectivo";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.Green;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.Green;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.Green;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.LimeGreen;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // 
            // radButton1
            // 
            this.radButton1.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radButton1.Image = global::Caja.Properties.Resources.Preview_24x24;
            this.radButton1.Location = new System.Drawing.Point(491, 436);
            this.radButton1.Name = "radButton1";
            // 
            // 
            // 
            this.radButton1.RootElement.ApplyShapeToControl = true;
            this.radButton1.Size = new System.Drawing.Size(122, 40);
            this.radButton1.TabIndex = 1;
            this.radButton1.Text = "&Imprimir";
            this.radButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.radButton1.ThemeName = "TelerikMetro";
            this.radButton1.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.radButton1.Click += new System.EventHandler(this.radButton1_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.radButton1.GetChildAt(0))).Image = global::Caja.Properties.Resources.Preview_24x24;
            ((Telerik.WinControls.UI.RadButtonElement)(this.radButton1.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.radButton1.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.radButton1.GetChildAt(0))).Text = "&Imprimir";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.radButton1.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // ExtraerEfectivo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.ClientSize = new System.Drawing.Size(800, 488);
            this.Controls.Add(this.radButton1);
            this.Controls.Add(this.ExtraccionGridControl);
            this.Controls.Add(this.radTitleBar1);
            this.Controls.Add(this.CancelarButton);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ExtraerEfectivo";
            this.Shape = this.roundRectShapeForm;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Extracción de Efectivo";
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionEfectivoGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMonedaRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMonedaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.RoundRectShape roundRectShapeForm;
        private System.Windows.Forms.BindingSource ExtraccionBindingSource;
        private CajaGridControl ExtraccionGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView ExtraccionEfectivoGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoMonedaId;
        private DevExpress.XtraGrid.Columns.GridColumn colImporte;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit2;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadButton CancelarButton;
        private DevExpress.XtraGrid.Columns.GridColumn colNota;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit3;
        private Telerik.WinControls.RoundRectShape roundRectShapeTitle;
        private Telerik.WinControls.UI.RadTitleBar radTitleBar1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit TipoMonedaRepositoryItemLookUpEdit;
        private System.Windows.Forms.BindingSource tipoMonedaBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCreado;
        private DevExpress.XtraGrid.Columns.GridColumn colTurnoId;
        private DevExpress.XtraGrid.Columns.GridColumn colCajaId;
        private Telerik.WinControls.UI.RadButton radButton1;
    }
}
