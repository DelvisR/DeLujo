namespace Caja.Interfaces
{
    partial class Turnos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Turnos));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.CancelarButton = new Telerik.WinControls.UI.RadButton();
            this.radTitleBar1 = new Telerik.WinControls.UI.RadTitleBar();
            this.roundRectShapeTitle = new Telerik.WinControls.RoundRectShape(this.components);
            this.TurnosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CerrarImageList = new System.Windows.Forms.ImageList(this.components);
            this.TurnosGridControl = new Caja.Controles.CajaGridControl();
            this.TurnosGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colFechaInicio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.FechaRepositoryItemDateEdit = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colCajas = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CajasRepositoryItemCheckedComboBoxEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit();
            this.cajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colCerrar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CerrarTurnoRepositoryItemButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.colFechaCierre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.VacioRepositoryItemButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.TurnoContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ActivarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DesactivarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaRepositoryItemDateEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaRepositoryItemDateEdit.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoRepositoryItemButtonEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VacioRepositoryItemButtonEdit)).BeginInit();
            this.TurnoContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 10;
            // 
            // CancelarButton
            // 
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Image = global::Caja.Properties.Resources.Delete;
            this.CancelarButton.Location = new System.Drawing.Point(801, 237);
            this.CancelarButton.Name = "CancelarButton";
            // 
            // 
            // 
            this.CancelarButton.RootElement.ApplyShapeToControl = true;
            this.CancelarButton.Size = new System.Drawing.Size(98, 40);
            this.CancelarButton.TabIndex = 4;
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
            this.radTitleBar1.Size = new System.Drawing.Size(903, 35);
            this.radTitleBar1.TabIndex = 25;
            this.radTitleBar1.TabStop = false;
            this.radTitleBar1.Text = "Turnos";
            this.radTitleBar1.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.radTitleBar1.GetChildAt(0))).Text = "Turnos";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.Navy;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.Navy;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.DarkBlue;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.Blue;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // 
            // roundRectShapeTitle
            // 
            this.roundRectShapeTitle.BottomLeftRounded = false;
            this.roundRectShapeTitle.BottomRightRounded = false;
            // 
            // TurnosBindingSource
            // 
            this.TurnosBindingSource.DataSource = typeof(CajaComun.Datos.Turno);
            // 
            // CerrarImageList
            // 
            this.CerrarImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("CerrarImageList.ImageStream")));
            this.CerrarImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.CerrarImageList.Images.SetKeyName(0, "error.png");
            // 
            // TurnosGridControl
            // 
            this.TurnosGridControl.DataSource = this.TurnosBindingSource;
            this.TurnosGridControl.DContext = null;
            this.TurnosGridControl.Location = new System.Drawing.Point(4, 36);
            this.TurnosGridControl.MainView = this.TurnosGridView;
            this.TurnosGridControl.MostrarBotonEliminarEnViews = "TurnosGridView";
            this.TurnosGridControl.MostrarBotonImprimirEnViews = null;
            this.TurnosGridControl.Name = "TurnosGridControl";
            this.TurnosGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit3,
            this.FechaRepositoryItemDateEdit,
            this.CerrarTurnoRepositoryItemButtonEdit,
            this.VacioRepositoryItemButtonEdit,
            this.CajasRepositoryItemCheckedComboBoxEdit});
            this.TurnosGridControl.ShowOnlyPredefinedDetails = true;
            this.TurnosGridControl.Size = new System.Drawing.Size(895, 195);
            this.TurnosGridControl.TabIndex = 28;
            this.TurnosGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.TurnosGridView});
            // 
            // TurnosGridView
            // 
            this.TurnosGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.Empty.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.TurnosGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.TurnosGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.TurnosGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(171)))), ((int)(((byte)(177)))));
            this.TurnosGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 14F);
            this.TurnosGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.TurnosGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.TurnosGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.TurnosGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.TurnosGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.TurnosGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.TurnosGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.TurnosGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.TurnosGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.TurnosGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.TurnosGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.TurnosGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.TurnosGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.TurnosGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(211)))), ((int)(((byte)(215)))));
            this.TurnosGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.TurnosGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.TurnosGridView.Appearance.HorzLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.TurnosGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.HorzLine.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.TurnosGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.TurnosGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.TurnosGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.TurnosGridView.Appearance.Preview.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.Preview.Options.UseFont = true;
            this.TurnosGridView.Appearance.Preview.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 14F);
            this.TurnosGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.Row.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.Row.Options.UseFont = true;
            this.TurnosGridView.Appearance.Row.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.TurnosGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(201)))), ((int)(((byte)(207)))));
            this.TurnosGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.TurnosGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.TurnosGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.TurnosGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.TurnosGridView.Appearance.VertLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.TurnosGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.TurnosGridView.Appearance.VertLine.Options.UseBorderColor = true;
            this.TurnosGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDescripcion,
            this.colFechaInicio,
            this.colCajas,
            this.colCerrar,
            this.colFechaCierre,
            this.gridColumn1});
            this.TurnosGridView.GridControl = this.TurnosGridControl;
            this.TurnosGridView.Name = "TurnosGridView";
            this.TurnosGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.TurnosGridView.OptionsCustomization.AllowGroup = false;
            this.TurnosGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.TurnosGridView.OptionsDetail.EnableMasterViewMode = false;
            this.TurnosGridView.OptionsMenu.EnableColumnMenu = false;
            this.TurnosGridView.OptionsMenu.EnableFooterMenu = false;
            this.TurnosGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.TurnosGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.TurnosGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.TurnosGridView.OptionsView.EnableAppearanceOddRow = true;
            this.TurnosGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.TurnosGridView.OptionsView.RowAutoHeight = true;
            this.TurnosGridView.OptionsView.ShowGroupPanel = false;
            this.TurnosGridView.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.TurnosGridView_CustomRowCellEdit);
            this.TurnosGridView.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.TurnosGridView_PopupMenuShowing);
            this.TurnosGridView.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.TurnosGridView_ShowingEditor);
            this.TurnosGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.TurnosGridView_InitNewRow);
            this.TurnosGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.TurnosGridView_ValidateRow);
            this.TurnosGridView.RowDeleted += TurnosGridViewOnRowDeleted;
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.ColumnEdit = this.repositoryItemTextEdit3;
            this.colDescripcion.FieldName = "Descripcion";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ToolTip = "Breve descripción del turno";
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 0;
            this.colDescripcion.Width = 532;
            // 
            // repositoryItemTextEdit3
            // 
            this.repositoryItemTextEdit3.Mask.BeepOnError = true;
            this.repositoryItemTextEdit3.Mask.EditMask = "[ _a-zA-Z0-9-]+";
            this.repositoryItemTextEdit3.Mask.IgnoreMaskBlank = false;
            this.repositoryItemTextEdit3.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemTextEdit3.Mask.ShowPlaceHolders = false;
            this.repositoryItemTextEdit3.MaxLength = 50;
            this.repositoryItemTextEdit3.Name = "repositoryItemTextEdit3";
            // 
            // colFechaInicio
            // 
            this.colFechaInicio.AppearanceCell.Options.UseTextOptions = true;
            this.colFechaInicio.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFechaInicio.AppearanceHeader.Options.UseTextOptions = true;
            this.colFechaInicio.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFechaInicio.Caption = "Fecha de Inicio";
            this.colFechaInicio.ColumnEdit = this.FechaRepositoryItemDateEdit;
            this.colFechaInicio.FieldName = "FechaInicio";
            this.colFechaInicio.Name = "colFechaInicio";
            this.colFechaInicio.OptionsColumn.FixedWidth = true;
            this.colFechaInicio.ToolTip = "Fecha de Inicio del Turno";
            this.colFechaInicio.Visible = true;
            this.colFechaInicio.VisibleIndex = 1;
            this.colFechaInicio.Width = 207;
            // 
            // FechaRepositoryItemDateEdit
            // 
            this.FechaRepositoryItemDateEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.FechaRepositoryItemDateEdit.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.FechaRepositoryItemDateEdit.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.FechaRepositoryItemDateEdit.Mask.BeepOnError = true;
            this.FechaRepositoryItemDateEdit.Mask.EditMask = "g";
            this.FechaRepositoryItemDateEdit.Mask.UseMaskAsDisplayFormat = true;
            this.FechaRepositoryItemDateEdit.Name = "FechaRepositoryItemDateEdit";
            // 
            // colCajas
            // 
            this.colCajas.Caption = "Limitar a Caja(s)";
            this.colCajas.ColumnEdit = this.CajasRepositoryItemCheckedComboBoxEdit;
            this.colCajas.FieldName = "Cajas";
            this.colCajas.Name = "colCajas";
            this.colCajas.Visible = true;
            this.colCajas.VisibleIndex = 2;
            this.colCajas.Width = 396;
            // 
            // CajasRepositoryItemCheckedComboBoxEdit
            // 
            this.CajasRepositoryItemCheckedComboBoxEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CajasRepositoryItemCheckedComboBoxEdit.DataSource = this.cajaBindingSource;
            this.CajasRepositoryItemCheckedComboBoxEdit.DisplayMember = "Descripcion";
            this.CajasRepositoryItemCheckedComboBoxEdit.Name = "CajasRepositoryItemCheckedComboBoxEdit";
            this.CajasRepositoryItemCheckedComboBoxEdit.SelectAllItemVisible = false;
            this.CajasRepositoryItemCheckedComboBoxEdit.ShowButtons = false;
            this.CajasRepositoryItemCheckedComboBoxEdit.ValueMember = "CajaId";
            // 
            // cajaBindingSource
            // 
            this.cajaBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            // 
            // colCerrar
            // 
            this.colCerrar.ColumnEdit = this.CerrarTurnoRepositoryItemButtonEdit;
            this.colCerrar.Name = "colCerrar";
            this.colCerrar.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.True;
            this.colCerrar.OptionsColumn.AllowMove = false;
            this.colCerrar.OptionsColumn.AllowShowHide = false;
            this.colCerrar.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colCerrar.OptionsColumn.FixedWidth = true;
            this.colCerrar.OptionsColumn.ShowCaption = false;
            this.colCerrar.OptionsColumn.TabStop = false;
            this.colCerrar.OptionsFilter.AllowAutoFilter = false;
            this.colCerrar.OptionsFilter.AllowFilter = false;
            this.colCerrar.Visible = true;
            this.colCerrar.VisibleIndex = 3;
            this.colCerrar.Width = 45;
            // 
            // CerrarTurnoRepositoryItemButtonEdit
            // 
            this.CerrarTurnoRepositoryItemButtonEdit.AutoHeight = false;
            this.CerrarTurnoRepositoryItemButtonEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::Caja.Properties.Resources.error, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "Cerrar Turno", null, null, true)});
            this.CerrarTurnoRepositoryItemButtonEdit.Name = "CerrarTurnoRepositoryItemButtonEdit";
            this.CerrarTurnoRepositoryItemButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.CerrarTurnoRepositoryItemButtonEdit.Click += new System.EventHandler(this.CerrarTurnoRepositoryItemButtonEdit_Click);
            // 
            // colFechaCierre
            // 
            this.colFechaCierre.FieldName = "FechaCierre";
            this.colFechaCierre.Name = "colFechaCierre";
            // 
            // gridColumn1
            // 
            this.gridColumn1.FieldName = "EstadoRegistro";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Width = 45;
            // 
            // VacioRepositoryItemButtonEdit
            // 
            this.VacioRepositoryItemButtonEdit.AutoHeight = false;
            this.VacioRepositoryItemButtonEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, false, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject2, "", null, null, true)});
            this.VacioRepositoryItemButtonEdit.Name = "VacioRepositoryItemButtonEdit";
            this.VacioRepositoryItemButtonEdit.ReadOnly = true;
            this.VacioRepositoryItemButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // TurnoContextMenuStrip
            // 
            this.TurnoContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ActivarToolStripMenuItem,
            this.DesactivarToolStripMenuItem});
            this.TurnoContextMenuStrip.Name = "CajaContextMenuStrip";
            this.TurnoContextMenuStrip.Size = new System.Drawing.Size(187, 80);
            this.TurnoContextMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.TurnoContextMenuStrip_ItemClicked);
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
            this.ActivarToolStripMenuItem.ToolTipText = "Activar este Turno";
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
            this.DesactivarToolStripMenuItem.ToolTipText = "Desactivar este Turno";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 253);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 15);
            this.label1.TabIndex = 29;
            this.label1.Text = "Clic Derecho Activar/Desactivar Turno";
            // 
            // Turnos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(903, 285);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TurnosGridControl);
            this.Controls.Add(this.radTitleBar1);
            this.Controls.Add(this.CancelarButton);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Turnos";
            this.Shape = this.roundRectShape1;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Turnos";
            this.Load += new System.EventHandler(this.Turnos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnosGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaRepositoryItemDateEdit.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaRepositoryItemDateEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoRepositoryItemButtonEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VacioRepositoryItemButtonEdit)).EndInit();
            this.TurnoContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadButton CancelarButton;
        private Telerik.WinControls.UI.RadTitleBar radTitleBar1;
        private Telerik.WinControls.RoundRectShape roundRectShapeTitle;
        private System.Windows.Forms.BindingSource TurnosBindingSource;
        private System.Windows.Forms.ImageList CerrarImageList;
        private Controles.CajaGridControl TurnosGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView TurnosGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit3;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaInicio;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit FechaRepositoryItemDateEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colCerrar;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit CerrarTurnoRepositoryItemButtonEdit;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit VacioRepositoryItemButtonEdit;
        private System.Windows.Forms.ContextMenuStrip TurnoContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem ActivarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DesactivarToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCierre;
        private DevExpress.XtraGrid.Columns.GridColumn colCajas;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit CajasRepositoryItemCheckedComboBoxEdit;
        private System.Windows.Forms.BindingSource cajaBindingSource;
    }
}
