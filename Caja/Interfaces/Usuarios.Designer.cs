using Caja.Controles;

namespace Caja.Interfaces
{
    partial class Usuarios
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
            this.RolesgridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colRolId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.RolRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.rolBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.UsuarioGridControl = new Caja.Controles.CajaGridControl();
            this.usuarioBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.UsuarioGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNombreCompleto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colNombreUsuario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colPassword = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.RolesgridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RolRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rolBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // RolesgridView
            // 
            this.RolesgridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(180)))));
            this.RolesgridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.RolesgridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.RolesgridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.RolesgridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(180)))));
            this.RolesgridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(199)))));
            this.RolesgridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(180)))));
            this.RolesgridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.RolesgridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.RolesgridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.RolesgridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(180)))));
            this.RolesgridView.Appearance.Empty.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.RolesgridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(154)))), ((int)(((byte)(119)))));
            this.RolesgridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.RolesgridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.RolesgridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.RolesgridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(29)))));
            this.RolesgridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.RolesgridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.RolesgridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.RolesgridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.RolesgridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.Olive;
            this.RolesgridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(50)))));
            this.RolesgridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RolesgridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FocusedRow.Options.UseFont = true;
            this.RolesgridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.RolesgridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.RolesgridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.RolesgridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.RolesgridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.RolesgridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(170)))));
            this.RolesgridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(170)))));
            this.RolesgridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.RolesgridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.RolesgridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(29)))));
            this.RolesgridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.RolesgridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.RolesgridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.RolesgridView.Appearance.GroupPanel.Options.UseFont = true;
            this.RolesgridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.RolesgridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(188)))), ((int)(((byte)(65)))));
            this.RolesgridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.RolesgridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.RolesgridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RolesgridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.RolesgridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.RolesgridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.RolesgridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.RolesgridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.RolesgridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.RolesgridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.RolesgridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.RolesgridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.RolesgridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.RolesgridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.RolesgridView.Appearance.Preview.ForeColor = System.Drawing.Color.Olive;
            this.RolesgridView.Appearance.Preview.Options.UseBackColor = true;
            this.RolesgridView.Appearance.Preview.Options.UseForeColor = true;
            this.RolesgridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RolesgridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.RolesgridView.Appearance.Row.Options.UseBackColor = true;
            this.RolesgridView.Appearance.Row.Options.UseFont = true;
            this.RolesgridView.Appearance.Row.Options.UseForeColor = true;
            this.RolesgridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(180)))));
            this.RolesgridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.RolesgridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(10)))));
            this.RolesgridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.RolesgridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.RolesgridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.RolesgridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Italic);
            this.RolesgridView.Appearance.TopNewRow.Options.UseFont = true;
            this.RolesgridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(160)))));
            this.RolesgridView.Appearance.VertLine.Options.UseBackColor = true;
            this.RolesgridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colRolId});
            this.RolesgridView.DetailHeight = 431;
            this.RolesgridView.GridControl = this.UsuarioGridControl;
            this.RolesgridView.Name = "RolesgridView";
            this.RolesgridView.OptionsCustomization.AllowGroup = false;
            this.RolesgridView.OptionsNavigation.AutoFocusNewRow = true;
            this.RolesgridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.RolesgridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.RolesgridView.OptionsView.RowAutoHeight = true;
            this.RolesgridView.OptionsView.ShowGroupPanel = false;
            this.RolesgridView.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            this.RolesgridView.ShownEditor += new System.EventHandler(this.PermisogridView_ShownEditor);
            this.RolesgridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.PermisogridView_ValidateRow);
            // 
            // colRolId
            // 
            this.colRolId.Caption = "Rol";
            this.colRolId.ColumnEdit = this.RolRepositoryItemLookUpEdit;
            this.colRolId.FieldName = "RolId";
            this.colRolId.MinWidth = 27;
            this.colRolId.Name = "colRolId";
            this.colRolId.Visible = true;
            this.colRolId.VisibleIndex = 0;
            this.colRolId.Width = 1239;
            // 
            // RolRepositoryItemLookUpEdit
            // 
            this.RolRepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RolRepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.RolRepositoryItemLookUpEdit.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RolRepositoryItemLookUpEdit.AppearanceDropDownHeader.Options.UseFont = true;
            this.RolRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.RolRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.RolRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Rol", 101, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Descripcion", "Descripción", 85, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.RolRepositoryItemLookUpEdit.DataSource = this.rolBindingSource;
            this.RolRepositoryItemLookUpEdit.DisplayMember = "Nombre";
            this.RolRepositoryItemLookUpEdit.Name = "RolRepositoryItemLookUpEdit";
            this.RolRepositoryItemLookUpEdit.NullText = "";
            this.RolRepositoryItemLookUpEdit.ValueMember = "RolId";
            this.RolRepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.RolRepositoryItemLookUpEdit_EditValueChanged);
            // 
            // rolBindingSource
            // 
            this.rolBindingSource.DataSource = typeof(CajaComun.Datos.Rol);
            // 
            // UsuarioGridControl
            // 
            this.UsuarioGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.UsuarioGridControl.DataSource = this.usuarioBindingSource;
            this.UsuarioGridControl.DContext = null;
            this.UsuarioGridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            gridLevelNode1.LevelTemplate = this.RolesgridView;
            gridLevelNode1.RelationName = "UsuarioRol";
            this.UsuarioGridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.UsuarioGridControl.Location = new System.Drawing.Point(16, 14);
            this.UsuarioGridControl.MainView = this.UsuarioGridView;
            this.UsuarioGridControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UsuarioGridControl.MaximumSize = new System.Drawing.Size(1067, 615);
            this.UsuarioGridControl.MostrarBotonEliminarEnViews = "UsuarioGridView,RolesgridView";
            this.UsuarioGridControl.MostrarBotonImprimirEnViews = null;
            this.UsuarioGridControl.Name = "UsuarioGridControl";
            this.UsuarioGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1,
            this.repositoryItemTextEdit3,
            this.RolRepositoryItemLookUpEdit});
            this.UsuarioGridControl.ShowOnlyPredefinedDetails = true;
            this.UsuarioGridControl.Size = new System.Drawing.Size(1051, 559);
            this.UsuarioGridControl.TabIndex = 1;
            this.UsuarioGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.UsuarioGridView,
            this.RolesgridView});
            // 
            // usuarioBindingSource
            // 
            this.usuarioBindingSource.DataSource = typeof(CajaComun.Datos.Usuario);
            // 
            // UsuarioGridView
            // 
            this.UsuarioGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.Empty.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.UsuarioGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.UsuarioGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.UsuarioGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UsuarioGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UsuarioGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.UsuarioGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.UsuarioGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.UsuarioGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.UsuarioGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.GroupRow.Options.UseFont = true;
            this.UsuarioGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UsuarioGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UsuarioGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.UsuarioGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.UsuarioGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.UsuarioGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UsuarioGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UsuarioGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.UsuarioGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.UsuarioGridView.Appearance.Preview.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.UsuarioGridView.Appearance.Preview.Options.UseFont = true;
            this.UsuarioGridView.Appearance.Preview.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UsuarioGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.UsuarioGridView.Appearance.Row.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.Row.Options.UseFont = true;
            this.UsuarioGridView.Appearance.Row.Options.UseForeColor = true;
            this.UsuarioGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UsuarioGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.UsuarioGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.UsuarioGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.UsuarioGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.UsuarioGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.UsuarioGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNombreCompleto,
            this.colNombreUsuario,
            this.colPassword,
            this.colEstadoRegistro});
            this.UsuarioGridView.DetailHeight = 431;
            this.UsuarioGridView.GridControl = this.UsuarioGridControl;
            this.UsuarioGridView.Name = "UsuarioGridView";
            this.UsuarioGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.UsuarioGridView.OptionsCustomization.AllowGroup = false;
            this.UsuarioGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.UsuarioGridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.UsuarioGridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.UsuarioGridView.OptionsDetail.EnableDetailToolTip = true;
            this.UsuarioGridView.OptionsDetail.ShowDetailTabs = false;
            this.UsuarioGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.UsuarioGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.UsuarioGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.UsuarioGridView.OptionsView.EnableAppearanceOddRow = true;
            this.UsuarioGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.UsuarioGridView.OptionsView.RowAutoHeight = true;
            this.UsuarioGridView.OptionsView.ShowGroupPanel = false;
            this.UsuarioGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.UsuarioGridView_InitNewRow);
            this.UsuarioGridView.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.UsuarioGridView_CellValueChanged);
            this.UsuarioGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.UsuarioGridView_ValidateRow);
            this.UsuarioGridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.UsuarioGridView_CustomUnboundColumnData);
            // 
            // colNombreCompleto
            // 
            this.colNombreCompleto.Caption = "Nombre y Apellidos";
            this.colNombreCompleto.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombreCompleto.FieldName = "NombreCompleto";
            this.colNombreCompleto.MinWidth = 27;
            this.colNombreCompleto.Name = "colNombreCompleto";
            this.colNombreCompleto.OptionsColumn.AllowSize = false;
            this.colNombreCompleto.ToolTip = "Nombres y Apellidos del usuario";
            this.colNombreCompleto.Visible = true;
            this.colNombreCompleto.VisibleIndex = 0;
            this.colNombreCompleto.Width = 661;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 50;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colNombreUsuario
            // 
            this.colNombreUsuario.Caption = "Usuario";
            this.colNombreUsuario.ColumnEdit = this.repositoryItemTextEdit2;
            this.colNombreUsuario.FieldName = "NombreUsuario";
            this.colNombreUsuario.MinWidth = 27;
            this.colNombreUsuario.Name = "colNombreUsuario";
            this.colNombreUsuario.OptionsColumn.AllowSize = false;
            this.colNombreUsuario.ToolTip = "Nombre corto para dicho usuario";
            this.colNombreUsuario.Visible = true;
            this.colNombreUsuario.VisibleIndex = 1;
            this.colNombreUsuario.Width = 403;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 20;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colPassword
            // 
            this.colPassword.Caption = "Contraseña";
            this.colPassword.ColumnEdit = this.repositoryItemTextEdit3;
            this.colPassword.FieldName = "Password";
            this.colPassword.MinWidth = 27;
            this.colPassword.Name = "colPassword";
            this.colPassword.OptionsColumn.AllowSize = false;
            this.colPassword.ToolTip = "Contraseña del usuario";
            this.colPassword.Visible = true;
            this.colPassword.VisibleIndex = 2;
            this.colPassword.Width = 312;
            // 
            // repositoryItemTextEdit3
            // 
            this.repositoryItemTextEdit3.MaxLength = 20;
            this.repositoryItemTextEdit3.Name = "repositoryItemTextEdit3";
            this.repositoryItemTextEdit3.UseSystemPasswordChar = true;
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 200;
            this.colEstadoRegistro.MinWidth = 27;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.AllowSize = false;
            this.colEstadoRegistro.ToolTip = "Estado del usuario";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 3;
            this.colEstadoRegistro.Width = 151;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor", 27, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit1.DataSource = this.EnumeradoEstadobindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Value";
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.PopupFormMinSize = new System.Drawing.Size(133, 0);
            this.repositoryItemLookUpEdit1.PopupSizeable = false;
            this.repositoryItemLookUpEdit1.ShowHeader = false;
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.UsuarioGridControl);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1083, 587);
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
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1083, 587);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.UsuarioGridControl;
            this.layoutControlItem1.ControlAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.FillControlToClientArea = false;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(32, 30);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1057, 563);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // Usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 587);
            this.Controls.Add(this.layoutControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Usuarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Usuarios";
            this.Load += new System.EventHandler(this.Usuarios_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RolesgridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RolRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rolBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private CajaGridControl UsuarioGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView UsuarioGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombreCompleto;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colPassword;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private System.Windows.Forms.BindingSource usuarioBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colNombreUsuario;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit3;
        private DevExpress.XtraGrid.Views.Grid.GridView RolesgridView;
        private DevExpress.XtraGrid.Columns.GridColumn colRolId;
        private System.Windows.Forms.BindingSource rolBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit RolRepositoryItemLookUpEdit;
    }
}