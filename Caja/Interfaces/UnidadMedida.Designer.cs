using Caja.Controles;

namespace Caja.Interfaces
{
    partial class UnidadMedida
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
            this.unidadMedidaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.UMgridControl = new Caja.Controles.CajaGridControl();
            this.UMgridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.unidadMedidaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMgridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMgridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // unidadMedidaBindingSource
            // 
            this.unidadMedidaBindingSource.DataSource = typeof(CajaComun.Datos.UnidadMedida);
            // 
            // UMgridControl
            // 
            this.UMgridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.UMgridControl.DataSource = this.unidadMedidaBindingSource;
            this.UMgridControl.DContext = null;
            this.UMgridControl.Location = new System.Drawing.Point(19, 12);
            this.UMgridControl.MainView = this.UMgridView;
            this.UMgridControl.MaximumSize = new System.Drawing.Size(700, 500);
            this.UMgridControl.MostrarBotonEliminarEnViews = "UMgridView";
            this.UMgridControl.Name = "UMgridControl";
            this.UMgridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1});
            this.UMgridControl.ShowOnlyPredefinedDetails = true;
            this.UMgridControl.Size = new System.Drawing.Size(700, 453);
            this.UMgridControl.TabIndex = 1;
            this.UMgridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.UMgridView});
            // 
            // UMgridView
            // 
            this.UMgridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.UMgridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.UMgridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.UMgridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UMgridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UMgridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.UMgridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.UMgridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.UMgridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.UMgridView.Appearance.Empty.Options.UseBackColor = true;
            this.UMgridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UMgridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UMgridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.UMgridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.UMgridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.UMgridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.UMgridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.UMgridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.UMgridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UMgridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.UMgridView.Appearance.FilterPanel.Options.UseFont = true;
            this.UMgridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.UMgridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.UMgridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.UMgridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.UMgridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.UMgridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.UMgridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.UMgridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UMgridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UMgridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.UMgridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.UMgridView.Appearance.FocusedRow.Options.UseFont = true;
            this.UMgridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.UMgridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UMgridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.UMgridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.UMgridView.Appearance.FooterPanel.Options.UseFont = true;
            this.UMgridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.UMgridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.UMgridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.UMgridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.UMgridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UMgridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.UMgridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.UMgridView.Appearance.GroupFooter.Options.UseFont = true;
            this.UMgridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.UMgridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.UMgridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UMgridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.UMgridView.Appearance.GroupPanel.Options.UseFont = true;
            this.UMgridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.UMgridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UMgridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.UMgridView.Appearance.GroupRow.Options.UseFont = true;
            this.UMgridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.UMgridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UMgridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UMgridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.UMgridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.UMgridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.UMgridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.UMgridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.UMgridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.UMgridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.UMgridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.UMgridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.UMgridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UMgridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UMgridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.OddRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.UMgridView.Appearance.OddRow.Options.UseForeColor = true;
            this.UMgridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UMgridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UMgridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.UMgridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.UMgridView.Appearance.Preview.Options.UseBackColor = true;
            this.UMgridView.Appearance.Preview.Options.UseBorderColor = true;
            this.UMgridView.Appearance.Preview.Options.UseFont = true;
            this.UMgridView.Appearance.Preview.Options.UseForeColor = true;
            this.UMgridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UMgridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UMgridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.UMgridView.Appearance.Row.Options.UseBackColor = true;
            this.UMgridView.Appearance.Row.Options.UseFont = true;
            this.UMgridView.Appearance.Row.Options.UseForeColor = true;
            this.UMgridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UMgridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.UMgridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.UMgridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UMgridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.UMgridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.UMgridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.UMgridView.Appearance.TopNewRow.Options.UseFont = true;
            this.UMgridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UMgridView.Appearance.VertLine.Options.UseBackColor = true;
            this.UMgridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNombre,
            this.colAbreviatura,
            this.colEstadoRegistro});
            this.UMgridView.GridControl = this.UMgridControl;
            this.UMgridView.Name = "UMgridView";
            this.UMgridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.UMgridView.OptionsCustomization.AllowGroup = false;
            this.UMgridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.UMgridView.OptionsDetail.EnableMasterViewMode = false;
            this.UMgridView.OptionsNavigation.AutoFocusNewRow = true;
            this.UMgridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.UMgridView.OptionsView.EnableAppearanceEvenRow = true;
            this.UMgridView.OptionsView.EnableAppearanceOddRow = true;
            this.UMgridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.UMgridView.OptionsView.RowAutoHeight = true;
            this.UMgridView.OptionsView.ShowGroupPanel = false;
            this.UMgridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.UMgridView_InitNewRow);
            this.UMgridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.UMgridView_ValidateRow);
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre descriptivo de la Unidad de Medida";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 0;
            this.colNombre.Width = 374;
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
            this.colAbreviatura.ToolTip = "Pequeña abreviatura de la Unidad de Medida";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 1;
            this.colAbreviatura.Width = 250;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 5;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 150;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.ToolTip = "Estado de la Unidad de Medida";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 2;
            this.colEstadoRegistro.Width = 98;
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
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.UMgridControl);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(738, 477);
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
            this.layoutControlGroup1.Size = new System.Drawing.Size(738, 477);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.UMgridControl;
            this.layoutControlItem1.ControlAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.FillControlToClientArea = false;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(24, 24);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(718, 457);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.Text = "layoutControlItem1";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextToControlDistance = 0;
            this.layoutControlItem1.TextVisible = false;
            // 
            // UnidadMedida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(738, 477);
            this.Controls.Add(this.layoutControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UnidadMedida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Unidades de Medida";
            this.Load += new System.EventHandler(this.UnidadMedida_Load);
            ((System.ComponentModel.ISupportInitialize)(this.unidadMedidaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMgridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMgridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource unidadMedidaBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private CajaGridControl UMgridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView UMgridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
    }
}