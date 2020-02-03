using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class FondosCambio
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
            this.fondoCambioBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.FondoGridControl = new DevExpress.XtraGrid.GridControl();
            this.FondoGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMoneda = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFondo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.CancelarButton = new Telerik.WinControls.UI.RadButton();
            this.AceptarButton = new Telerik.WinControls.UI.RadButton();
            this.radTitleBar1 = new Telerik.WinControls.UI.RadTitleBar();
            this.roundRectShapeTitle = new Telerik.WinControls.RoundRectShape(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.fondoCambioBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // roundRectShapeForm
            // 
            this.roundRectShapeForm.Radius = 10;
            // 
            // fondoCambioBindingSource
            // 
            this.fondoCambioBindingSource.DataSource = typeof(FondoCambio);
            // 
            // FondoGridControl
            // 
            this.FondoGridControl.DataSource = this.fondoCambioBindingSource;
            this.FondoGridControl.Location = new System.Drawing.Point(12, 44);
            this.FondoGridControl.MainView = this.FondoGridView;
            this.FondoGridControl.Name = "FondoGridControl";
            this.FondoGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemSpinEdit2});
            this.FondoGridControl.ShowOnlyPredefinedDetails = true;
            this.FondoGridControl.Size = new System.Drawing.Size(309, 156);
            this.FondoGridControl.TabIndex = 1;
            this.FondoGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.FondoGridView});
            // 
            // FondoGridView
            // 
            this.FondoGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(205)))), ((int)(((byte)(220)))));
            this.FondoGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.FondoGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.FondoGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.FondoGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(205)))), ((int)(((byte)(220)))));
            this.FondoGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(218)))), ((int)(((byte)(228)))));
            this.FondoGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(205)))), ((int)(((byte)(220)))));
            this.FondoGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.FondoGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.FondoGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.FondoGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(205)))), ((int)(((byte)(220)))));
            this.FondoGridView.Appearance.Empty.Options.UseBackColor = true;
            this.FondoGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite;
            this.FondoGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.FondoGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.FondoGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.FondoGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.FondoGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.FondoGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.FondoGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.FondoGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.FondoGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.FondoGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(58)))), ((int)(((byte)(81)))));
            this.FondoGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.FondoGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(128)))), ((int)(((byte)(151)))));
            this.FondoGridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(178)))), ((int)(((byte)(201)))));
            this.FondoGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.FondoGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.FondoGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.FondoGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.FondoGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.FondoGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.FondoGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.FondoGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.FondoGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.FondoGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.FondoGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.FondoGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.FondoGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.FondoGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.FondoGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.FondoGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.FondoGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(128)))), ((int)(((byte)(151)))));
            this.FondoGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Silver;
            this.FondoGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.FondoGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.FondoGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.FondoGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.FondoGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.FondoGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.FondoGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.FondoGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(220)))), ((int)(((byte)(227)))));
            this.FondoGridView.Appearance.OddRow.BackColor2 = System.Drawing.Color.White;
            this.FondoGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.FondoGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.FondoGridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.FondoGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(128)))), ((int)(((byte)(151)))));
            this.FondoGridView.Appearance.Preview.Options.UseBackColor = true;
            this.FondoGridView.Appearance.Preview.Options.UseForeColor = true;
            this.FondoGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.FondoGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.FondoGridView.Appearance.Row.Options.UseBackColor = true;
            this.FondoGridView.Appearance.Row.Options.UseFont = true;
            this.FondoGridView.Appearance.Row.Options.UseForeColor = true;
            this.FondoGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(205)))), ((int)(((byte)(220)))));
            this.FondoGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.FondoGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(138)))), ((int)(((byte)(161)))));
            this.FondoGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.FondoGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.FondoGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.FondoGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.FondoGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.FondoGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMoneda,
            this.colFondo});
            this.FondoGridView.GridControl = this.FondoGridControl;
            this.FondoGridView.Name = "FondoGridView";
            this.FondoGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.FondoGridView.OptionsCustomization.AllowGroup = false;
            this.FondoGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.FondoGridView.OptionsDetail.EnableMasterViewMode = false;
            this.FondoGridView.OptionsMenu.EnableColumnMenu = false;
            this.FondoGridView.OptionsNavigation.UseTabKey = false;
            this.FondoGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.FondoGridView.OptionsView.EnableAppearanceOddRow = true;
            this.FondoGridView.OptionsView.RowAutoHeight = true;
            this.FondoGridView.OptionsView.ShowGroupPanel = false;
            this.FondoGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            // 
            // colMoneda
            // 
            this.colMoneda.Caption = "Moneda";
            this.colMoneda.FieldName = "Moneda";
            this.colMoneda.Name = "colMoneda";
            this.colMoneda.OptionsColumn.AllowEdit = false;
            this.colMoneda.OptionsColumn.AllowFocus = false;
            this.colMoneda.ToolTip = "Tipo de Moneda";
            this.colMoneda.Visible = true;
            this.colMoneda.VisibleIndex = 0;
            this.colMoneda.Width = 127;
            // 
            // colFondo
            // 
            this.colFondo.AppearanceHeader.Options.UseTextOptions = true;
            this.colFondo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFondo.Caption = "Fondo";
            this.colFondo.ColumnEdit = this.repositoryItemSpinEdit2;
            this.colFondo.FieldName = "Valor";
            this.colFondo.Name = "colFondo";
            this.colFondo.ToolTip = "Fondo para Cambio";
            this.colFondo.Visible = true;
            this.colFondo.VisibleIndex = 1;
            this.colFondo.Width = 164;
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
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 30;
            // 
            // CancelarButton
            // 
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Image = global::Caja.Properties.Resources.Delete;
            this.CancelarButton.Location = new System.Drawing.Point(199, 206);
            this.CancelarButton.Name = "CancelarButton";
            // 
            // 
            // 
            this.CancelarButton.RootElement.ApplyShapeToControl = true;
            this.CancelarButton.Size = new System.Drawing.Size(122, 40);
            this.CancelarButton.TabIndex = 4;
            this.CancelarButton.Text = "Ce&rrar";
            this.CancelarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelarButton.ThemeName = "TelerikMetro";
            this.CancelarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.Delete;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Text = "Ce&rrar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CancelarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // AceptarButton
            // 
            this.AceptarButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.AceptarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarButton.Image = global::Caja.Properties.Resources.ok;
            this.AceptarButton.Location = new System.Drawing.Point(12, 206);
            this.AceptarButton.Name = "AceptarButton";
            // 
            // 
            // 
            this.AceptarButton.RootElement.ApplyShapeToControl = true;
            this.AceptarButton.Size = new System.Drawing.Size(122, 40);
            this.AceptarButton.TabIndex = 3;
            this.AceptarButton.Text = "&Confirmar";
            this.AceptarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AceptarButton.ThemeName = "TelerikMetro";
            this.AceptarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.AceptarButton.Click += new System.EventHandler(this.AceptarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.ok;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Text = "&Confirmar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.AceptarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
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
            this.radTitleBar1.Size = new System.Drawing.Size(334, 35);
            this.radTitleBar1.TabIndex = 25;
            this.radTitleBar1.TabStop = false;
            this.radTitleBar1.Text = "Fondo para Cambio";
            this.radTitleBar1.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.radTitleBar1.GetChildAt(0))).Text = "Fondo para Cambio";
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
            // FondosCambio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(334, 259);
            this.Controls.Add(this.radTitleBar1);
            this.Controls.Add(this.CancelarButton);
            this.Controls.Add(this.AceptarButton);
            this.Controls.Add(this.FondoGridControl);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FondosCambio";
            this.Shape = this.roundRectShapeForm;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fondo para Cambio";
            ((System.ComponentModel.ISupportInitialize)(this.fondoCambioBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.RoundRectShape roundRectShapeForm;
        private System.Windows.Forms.BindingSource fondoCambioBindingSource;
        private DevExpress.XtraGrid.GridControl FondoGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView FondoGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colMoneda;
        private DevExpress.XtraGrid.Columns.GridColumn colFondo;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit2;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadButton CancelarButton;
        private Telerik.WinControls.UI.RadButton AceptarButton;
        private Telerik.WinControls.UI.RadTitleBar radTitleBar1;
        private Telerik.WinControls.RoundRectShape roundRectShapeTitle;
    }
}
