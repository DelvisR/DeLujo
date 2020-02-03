namespace Caja.Interfaces
{
    partial class TipoArea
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
            this.AreasgridControl = new Caja.Controles.CajaGridControl();
            this.TipoAreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AreasgridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.ImpresoraRepositoryItemComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.PapelRepositoryItemComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoAreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PapelRepositoryItemComboBox)).BeginInit();
            this.SuspendLayout();
            // 
            // AreasgridControl
            // 
            this.AreasgridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AreasgridControl.DataSource = this.TipoAreaBindingSource;
            this.AreasgridControl.DContext = null;
            this.AreasgridControl.Location = new System.Drawing.Point(-2, 1);
            this.AreasgridControl.MainView = this.AreasgridView;
            this.AreasgridControl.MostrarBotonEliminarEnViews = "AreasgridView";
            this.AreasgridControl.MostrarBotonImprimirEnViews = null;
            this.AreasgridControl.Name = "AreasgridControl";
            this.AreasgridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1,
            this.ImpresoraRepositoryItemComboBox,
            this.PapelRepositoryItemComboBox});
            this.AreasgridControl.ShowOnlyPredefinedDetails = true;
            this.AreasgridControl.Size = new System.Drawing.Size(615, 237);
            this.AreasgridControl.TabIndex = 2;
            this.AreasgridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.AreasgridView});
            // 
            // TipoAreaBindingSource
            // 
            this.TipoAreaBindingSource.DataSource = typeof(CajaComun.Datos.TipoArea);
            // 
            // AreasgridView
            // 
            this.AreasgridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.Empty.Options.UseBackColor = true;
            this.AreasgridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FilterPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.AreasgridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.AreasgridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreasgridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreasgridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseFont = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreasgridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreasgridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.AreasgridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.AreasgridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.AreasgridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.OddRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.OddRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreasgridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreasgridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.AreasgridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.AreasgridView.Appearance.Preview.Options.UseBackColor = true;
            this.AreasgridView.Appearance.Preview.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.Preview.Options.UseFont = true;
            this.AreasgridView.Appearance.Preview.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreasgridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.Row.Options.UseBackColor = true;
            this.AreasgridView.Appearance.Row.Options.UseFont = true;
            this.AreasgridView.Appearance.Row.Options.UseForeColor = true;
            this.AreasgridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.AreasgridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreasgridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.AreasgridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.TopNewRow.Options.UseFont = true;
            this.AreasgridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.VertLine.Options.UseBackColor = true;
            this.AreasgridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colEstadoRegistro});
            this.AreasgridView.GridControl = this.AreasgridControl;
            this.AreasgridView.Name = "AreasgridView";
            this.AreasgridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.AreasgridView.OptionsCustomization.AllowGroup = false;
            this.AreasgridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.AreasgridView.OptionsDetail.EnableMasterViewMode = false;
            this.AreasgridView.OptionsNavigation.AutoFocusNewRow = true;
            this.AreasgridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.AreasgridView.OptionsView.EnableAppearanceEvenRow = true;
            this.AreasgridView.OptionsView.EnableAppearanceOddRow = true;
            this.AreasgridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.AreasgridView.OptionsView.RowAutoHeight = true;
            this.AreasgridView.OptionsView.ShowGroupPanel = false;
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ToolTip = "Código del Área";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            // 
            // colNombre
            // 
            this.colNombre.Caption = "Área";
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "Descripcion";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre descriptivo del Área";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 1;
            this.colNombre.Width = 232;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 50;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.FixedWidth = true;
            this.colEstadoRegistro.ToolTip = "Estado del Área";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 2;
            this.colEstadoRegistro.Width = 80;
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
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 20;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // ImpresoraRepositoryItemComboBox
            // 
            this.ImpresoraRepositoryItemComboBox.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ImpresoraRepositoryItemComboBox.MaxLength = 50;
            this.ImpresoraRepositoryItemComboBox.Name = "ImpresoraRepositoryItemComboBox";
            // 
            // PapelRepositoryItemComboBox
            // 
            this.PapelRepositoryItemComboBox.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PapelRepositoryItemComboBox.MaxLength = 25;
            this.PapelRepositoryItemComboBox.Name = "PapelRepositoryItemComboBox";
            // 
            // TipoArea
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(611, 261);
            this.Controls.Add(this.AreasgridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TipoArea";
            this.Text = "TipoArea";
            this.Load += new System.EventHandler(this.TipoArea_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoAreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PapelRepositoryItemComboBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controles.CajaGridControl AreasgridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView AreasgridView;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox ImpresoraRepositoryItemComboBox;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox PapelRepositoryItemComboBox;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private System.Windows.Forms.BindingSource TipoAreaBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
    }
}