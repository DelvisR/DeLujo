using Caja.Controles;

namespace Caja.Interfaces
{
    partial class TiposMoneda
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
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            this.BilleteMonedaGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTipoMonedaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTipoBilleteMenudoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoBilleteMonedaRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.TipoBilleteMenudoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colBMEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EstadoRegistroRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MonedasGridControl = new Caja.Controles.CajaGridControl();
            this.MonedasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MonedasGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colForanea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIndiceConversion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.IndiceConversionRepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colFondo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.BorrarRepositoryItemImageComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            this.repositoryItemImageComboBox3 = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            this.repositoryItemImageComboBox2 = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            this.repositoryItemImageComboBox1 = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMonedaGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoBilleteMonedaRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoBilleteMenudoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoRegistroRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IndiceConversionRepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BorrarRepositoryItemImageComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BilleteMonedaGridView
            // 
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(228)))), ((int)(((byte)(206)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.BilleteMonedaGridView.Appearance.Empty.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite;
            this.BilleteMonedaGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.BilleteMonedaGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(123)))), ((int)(((byte)(93)))));
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(33)))), ((int)(((byte)(3)))));
            this.BilleteMonedaGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.BilleteMonedaGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.BilleteMonedaGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(81)))), ((int)(((byte)(30)))));
            this.BilleteMonedaGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.BilleteMonedaGridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(201)))), ((int)(((byte)(150)))));
            this.BilleteMonedaGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.BilleteMonedaGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.BilleteMonedaGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.BilleteMonedaGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.BilleteMonedaGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(63)))), ((int)(((byte)(33)))));
            this.BilleteMonedaGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.BilleteMonedaGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.BilleteMonedaGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.BilleteMonedaGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.BilleteMonedaGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.BilleteMonedaGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.BilleteMonedaGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.BilleteMonedaGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.BilleteMonedaGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.BilleteMonedaGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.BilleteMonedaGridView.Appearance.OddRow.BackColor2 = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.BilleteMonedaGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(229)))));
            this.BilleteMonedaGridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.BilleteMonedaGridView.Appearance.Preview.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.Preview.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.BilleteMonedaGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.BilleteMonedaGridView.Appearance.Row.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.Row.Options.UseFont = true;
            this.BilleteMonedaGridView.Appearance.Row.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.BilleteMonedaGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(161)))), ((int)(((byte)(110)))));
            this.BilleteMonedaGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.BilleteMonedaGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.BilleteMonedaGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.BilleteMonedaGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.BilleteMonedaGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.BilleteMonedaGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.BilleteMonedaGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTipoMonedaId,
            this.colTipoBilleteMenudoId,
            this.colBMEstadoRegistro});
            this.BilleteMonedaGridView.GridControl = this.MonedasGridControl;
            this.BilleteMonedaGridView.Name = "BilleteMonedaGridView";
            this.BilleteMonedaGridView.OptionsCustomization.AllowGroup = false;
            this.BilleteMonedaGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.BilleteMonedaGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.BilleteMonedaGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.BilleteMonedaGridView.OptionsView.EnableAppearanceOddRow = true;
            this.BilleteMonedaGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.BilleteMonedaGridView.OptionsView.RowAutoHeight = true;
            this.BilleteMonedaGridView.OptionsView.ShowGroupPanel = false;
            this.BilleteMonedaGridView.ViewCaption = "Monedas / Billetes permitidos";
            this.BilleteMonedaGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.GridView_InitNewRow);
            this.BilleteMonedaGridView.ShownEditor += new System.EventHandler(this.BilleteMonedaGridView_ShownEditor);
            this.BilleteMonedaGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.BilleteMonedaGridView_ValidateRow);
            // 
            // colTipoMonedaId
            // 
            this.colTipoMonedaId.FieldName = "TipoMonedaId";
            this.colTipoMonedaId.Name = "colTipoMonedaId";
            // 
            // colTipoBilleteMenudoId
            // 
            this.colTipoBilleteMenudoId.Caption = "Billete / Menudo";
            this.colTipoBilleteMenudoId.ColumnEdit = this.TipoBilleteMonedaRepositoryItemLookUpEdit;
            this.colTipoBilleteMenudoId.FieldName = "TipoBilleteMenudoId";
            this.colTipoBilleteMenudoId.Name = "colTipoBilleteMenudoId";
            this.colTipoBilleteMenudoId.Visible = true;
            this.colTipoBilleteMenudoId.VisibleIndex = 0;
            // 
            // TipoBilleteMonedaRepositoryItemLookUpEdit
            // 
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11F);
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 11F);
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.AppearanceDropDownHeader.Options.UseFont = true;
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Nombre", 47, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Valor", "Valor", 34, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far)});
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.DataSource = this.TipoBilleteMenudoBindingSource;
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.DisplayMember = "Nombre";
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.Name = "TipoBilleteMonedaRepositoryItemLookUpEdit";
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.ValueMember = "TipoBilleteMenudoId";
            this.TipoBilleteMonedaRepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.TipoBilleteMonedaRepositoryItemLookUpEdit_EditValueChanged);
            // 
            // TipoBilleteMenudoBindingSource
            // 
            this.TipoBilleteMenudoBindingSource.DataSource = typeof(CajaComun.Datos.TipoBilleteMenudo);
            // 
            // colBMEstadoRegistro
            // 
            this.colBMEstadoRegistro.AppearanceCell.Options.UseTextOptions = true;
            this.colBMEstadoRegistro.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colBMEstadoRegistro.AppearanceHeader.Options.UseTextOptions = true;
            this.colBMEstadoRegistro.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colBMEstadoRegistro.Caption = "Estado";
            this.colBMEstadoRegistro.ColumnEdit = this.EstadoRegistroRepositoryItemLookUpEdit;
            this.colBMEstadoRegistro.FieldName = "EstadoRegistro";
            this.colBMEstadoRegistro.MaxWidth = 140;
            this.colBMEstadoRegistro.Name = "colBMEstadoRegistro";
            this.colBMEstadoRegistro.OptionsColumn.FixedWidth = true;
            this.colBMEstadoRegistro.Visible = true;
            this.colBMEstadoRegistro.VisibleIndex = 1;
            this.colBMEstadoRegistro.Width = 140;
            // 
            // EstadoRegistroRepositoryItemLookUpEdit
            // 
            this.EstadoRegistroRepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.EstadoRegistroRepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.EstadoRegistroRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.EstadoRegistroRepositoryItemLookUpEdit.BestFitRowCount = 3;
            this.EstadoRegistroRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EstadoRegistroRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.EstadoRegistroRepositoryItemLookUpEdit.DataSource = this.EnumeradoEstadobindingSource;
            this.EstadoRegistroRepositoryItemLookUpEdit.DisplayMember = "Value";
            this.EstadoRegistroRepositoryItemLookUpEdit.DropDownRows = 3;
            this.EstadoRegistroRepositoryItemLookUpEdit.Name = "EstadoRegistroRepositoryItemLookUpEdit";
            this.EstadoRegistroRepositoryItemLookUpEdit.NullText = "";
            this.EstadoRegistroRepositoryItemLookUpEdit.PopupFormMinSize = new System.Drawing.Size(100, 0);
            this.EstadoRegistroRepositoryItemLookUpEdit.PopupSizeable = false;
            this.EstadoRegistroRepositoryItemLookUpEdit.ShowHeader = false;
            this.EstadoRegistroRepositoryItemLookUpEdit.ValueMember = "Key";
            // 
            // MonedasGridControl
            // 
            this.MonedasGridControl.DataSource = this.MonedasBindingSource;
            this.MonedasGridControl.DContext = null;
            this.MonedasGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridLevelNode1.LevelTemplate = this.BilleteMonedaGridView;
            gridLevelNode1.RelationName = "MonedaBilleteMenudo";
            this.MonedasGridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.MonedasGridControl.Location = new System.Drawing.Point(0, 0);
            this.MonedasGridControl.MainView = this.MonedasGridView;
            this.MonedasGridControl.MostrarBotonEliminarEnViews = "MonedasGridView,BilleteMonedaGridView";
            this.MonedasGridControl.Name = "MonedasGridControl";
            this.MonedasGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.EstadoRegistroRepositoryItemLookUpEdit,
            this.repositoryItemSpinEdit2,
            this.TipoBilleteMonedaRepositoryItemLookUpEdit,
            this.IndiceConversionRepositoryItemCalcEdit});
            this.MonedasGridControl.ShowOnlyPredefinedDetails = true;
            this.MonedasGridControl.Size = new System.Drawing.Size(965, 477);
            this.MonedasGridControl.TabIndex = 1;
            this.MonedasGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.MonedasGridView,
            this.BilleteMonedaGridView});
            // 
            // MonedasBindingSource
            // 
            this.MonedasBindingSource.DataSource = typeof(CajaComun.Datos.TipoMoneda);
            // 
            // MonedasGridView
            // 
            this.MonedasGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11F);
            this.MonedasGridView.Appearance.DetailTip.Options.UseFont = true;
            this.MonedasGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.Empty.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.MonedasGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.MonedasGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.MonedasGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.MonedasGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.MonedasGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.MonedasGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.MonedasGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MonedasGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.MonedasGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.MonedasGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.MonedasGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.MonedasGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.MonedasGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.MonedasGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.MonedasGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.MonedasGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.GroupRow.Options.UseFont = true;
            this.MonedasGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.MonedasGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.MonedasGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.MonedasGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.MonedasGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.MonedasGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.MonedasGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.MonedasGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.MonedasGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.MonedasGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.MonedasGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.MonedasGridView.Appearance.Preview.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.MonedasGridView.Appearance.Preview.Options.UseFont = true;
            this.MonedasGridView.Appearance.Preview.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.MonedasGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MonedasGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.MonedasGridView.Appearance.Row.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.Row.Options.UseFont = true;
            this.MonedasGridView.Appearance.Row.Options.UseForeColor = true;
            this.MonedasGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.MonedasGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.MonedasGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.MonedasGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.MonedasGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.MonedasGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.MonedasGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.MonedasGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.MonedasGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNombre,
            this.colAbreviatura,
            this.colForanea,
            this.colIndiceConversion,
            this.colFondo,
            this.colEstadoRegistro});
            this.MonedasGridView.GridControl = this.MonedasGridControl;
            this.MonedasGridView.Name = "MonedasGridView";
            this.MonedasGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.MonedasGridView.OptionsCustomization.AllowGroup = false;
            this.MonedasGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.MonedasGridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.MonedasGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.MonedasGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.MonedasGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.MonedasGridView.OptionsView.EnableAppearanceOddRow = true;
            this.MonedasGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.MonedasGridView.OptionsView.RowAutoHeight = true;
            this.MonedasGridView.OptionsView.ShowGroupPanel = false;
            this.MonedasGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.GridView_InitNewRow);
            this.MonedasGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.TiposMonedaGridView_ValidateRow);
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre descriptivo del Tipo de Moneda";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 0;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 20;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colAbreviatura
            // 
            this.colAbreviatura.ColumnEdit = this.repositoryItemTextEdit2;
            this.colAbreviatura.FieldName = "Abreviatura";
            this.colAbreviatura.MaxWidth = 250;
            this.colAbreviatura.Name = "colAbreviatura";
            this.colAbreviatura.ToolTip = "Pequeña abreviatura del Tipo de Moneda";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 1;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 5;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colForanea
            // 
            this.colForanea.AppearanceCell.Options.UseTextOptions = true;
            this.colForanea.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colForanea.AppearanceHeader.Options.UseTextOptions = true;
            this.colForanea.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colForanea.Caption = "Foránea";
            this.colForanea.FieldName = "Foranea";
            this.colForanea.Name = "colForanea";
            this.colForanea.OptionsColumn.FixedWidth = true;
            this.colForanea.ToolTip = "Si es Moneda extrangera";
            this.colForanea.Visible = true;
            this.colForanea.VisibleIndex = 2;
            this.colForanea.Width = 115;
            // 
            // colIndiceConversion
            // 
            this.colIndiceConversion.AppearanceHeader.Options.UseTextOptions = true;
            this.colIndiceConversion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colIndiceConversion.Caption = "Índice Conversión";
            this.colIndiceConversion.ColumnEdit = this.IndiceConversionRepositoryItemCalcEdit;
            this.colIndiceConversion.DisplayFormat.FormatString = "0.00000";
            this.colIndiceConversion.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colIndiceConversion.FieldName = "IndiceConversion";
            this.colIndiceConversion.Name = "colIndiceConversion";
            this.colIndiceConversion.OptionsColumn.FixedWidth = true;
            this.colIndiceConversion.ToolTip = "Índice de Conversión según Moneda Base declarada en la Configuración";
            this.colIndiceConversion.Visible = true;
            this.colIndiceConversion.VisibleIndex = 3;
            this.colIndiceConversion.Width = 165;
            // 
            // IndiceConversionRepositoryItemCalcEdit
            // 
            this.IndiceConversionRepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.IndiceConversionRepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.IndiceConversionRepositoryItemCalcEdit.Mask.EditMask = "\\d{0,5}(\\.\\d{0,5})?";
            this.IndiceConversionRepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.IndiceConversionRepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.IndiceConversionRepositoryItemCalcEdit.Name = "IndiceConversionRepositoryItemCalcEdit";
            this.IndiceConversionRepositoryItemCalcEdit.Precision = 5;
            this.IndiceConversionRepositoryItemCalcEdit.ShowCloseButton = true;
            // 
            // colFondo
            // 
            this.colFondo.AppearanceHeader.Options.UseTextOptions = true;
            this.colFondo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colFondo.Caption = "Fondo p/ Cambio";
            this.colFondo.ColumnEdit = this.repositoryItemSpinEdit2;
            this.colFondo.FieldName = "FondoCambio";
            this.colFondo.Name = "colFondo";
            this.colFondo.OptionsColumn.FixedWidth = true;
            this.colFondo.ToolTip = "Fondo para Cambio predeterminado";
            this.colFondo.Visible = true;
            this.colFondo.VisibleIndex = 4;
            this.colFondo.Width = 154;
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
            this.repositoryItemSpinEdit2.Mask.EditMask = "(\\d{1,5})?(\\.\\d{0,2})?";
            this.repositoryItemSpinEdit2.Mask.IgnoreMaskBlank = false;
            this.repositoryItemSpinEdit2.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemSpinEdit2.Mask.ShowPlaceHolders = false;
            this.repositoryItemSpinEdit2.MaxLength = 8;
            this.repositoryItemSpinEdit2.MaxValue = new decimal(new int[] {
            9999999,
            0,
            0,
            131072});
            this.repositoryItemSpinEdit2.Name = "repositoryItemSpinEdit2";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.AppearanceCell.Options.UseTextOptions = true;
            this.colEstadoRegistro.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstadoRegistro.AppearanceHeader.Options.UseTextOptions = true;
            this.colEstadoRegistro.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.EstadoRegistroRepositoryItemLookUpEdit;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 150;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.FixedWidth = true;
            this.colEstadoRegistro.ToolTip = "Estado del Tipo de Moneda";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 5;
            this.colEstadoRegistro.Width = 140;
            // 
            // BorrarRepositoryItemImageComboBox
            // 
            this.BorrarRepositoryItemImageComboBox.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.BorrarRepositoryItemImageComboBox.Items.AddRange(new DevExpress.XtraEditors.Controls.ImageComboBoxItem[] {
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("Borrar", true, 0)});
            this.BorrarRepositoryItemImageComboBox.Name = "BorrarRepositoryItemImageComboBox";
            this.BorrarRepositoryItemImageComboBox.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.BorrarRepositoryItemImageComboBox.ShowToolTipForTrimmedText = DevExpress.Utils.DefaultBoolean.True;
            // 
            // repositoryItemImageComboBox3
            // 
            this.repositoryItemImageComboBox3.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.repositoryItemImageComboBox3.Items.AddRange(new DevExpress.XtraEditors.Controls.ImageComboBoxItem[] {
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("Borrar", true, 0)});
            this.repositoryItemImageComboBox3.Name = "repositoryItemImageComboBox3";
            this.repositoryItemImageComboBox3.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.repositoryItemImageComboBox3.ShowToolTipForTrimmedText = DevExpress.Utils.DefaultBoolean.True;
            // 
            // repositoryItemImageComboBox2
            // 
            this.repositoryItemImageComboBox2.Name = "repositoryItemImageComboBox2";
            // 
            // repositoryItemImageComboBox1
            // 
            this.repositoryItemImageComboBox1.Name = "repositoryItemImageComboBox1";
            // 
            // TiposMoneda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 477);
            this.Controls.Add(this.MonedasGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TiposMoneda";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tipos de Monedas";
            this.Load += new System.EventHandler(this.TiposMoneda_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BilleteMonedaGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoBilleteMonedaRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoBilleteMenudoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoRegistroRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MonedasGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IndiceConversionRepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BorrarRepositoryItemImageComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageComboBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource MonedasBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private Controles.CajaGridControl MonedasGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView MonedasGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit EstadoRegistroRepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colForanea;
        private DevExpress.XtraGrid.Columns.GridColumn colIndiceConversion;
        private DevExpress.XtraGrid.Columns.GridColumn colFondo;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit2;
        private DevExpress.XtraGrid.Views.Grid.GridView BilleteMonedaGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoBilleteMenudoId;
        private System.Windows.Forms.BindingSource TipoBilleteMenudoBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit TipoBilleteMonedaRepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colBMEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repositoryItemImageComboBox2;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repositoryItemImageComboBox1;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoMonedaId;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox BorrarRepositoryItemImageComboBox;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repositoryItemImageComboBox3;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit IndiceConversionRepositoryItemCalcEdit;
    }
}