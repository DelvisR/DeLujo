namespace Caja.Interfaces
{
    partial class DeclaracionEfectivos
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
            this.repositoryItemSpinEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.DecEfectBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.AceptarButton = new Telerik.WinControls.UI.RadButton();
            this.roundRectShapeTitle = new Telerik.WinControls.RoundRectShape(this.components);
            this.radTitleBar1 = new Telerik.WinControls.UI.RadTitleBar();
            this.DecEfectGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMoneda = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMonedaAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBilleteMenudo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colValor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporte = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIndice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteTasa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DecEfectGridControl = new DevExpress.XtraGrid.GridControl();
            this.LimpiarButton = new Telerik.WinControls.UI.RadButton();
            this.FondoTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.ExtraccionesTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.EfectivoTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.DescuentosTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.PropinaLabelControl = new DevExpress.XtraEditors.LabelControl();
            this.PropinaTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.EfectivoEnCajaTtextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.DiferenciaTextEdit = new DevExpress.XtraEditors.TextEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.EfectivoTotalTextEdit = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LimpiarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionesTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DescuentosTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PropinaTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoEnCajaTtextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DiferenciaTextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoTotalTextEdit.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // repositoryItemSpinEdit2
            // 
            this.repositoryItemSpinEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit2.DisplayFormat.FormatString = "# ### ##0.00";
            this.repositoryItemSpinEdit2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemSpinEdit2.EditFormat.FormatString = "# ### ##0.00";
            this.repositoryItemSpinEdit2.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemSpinEdit2.IsFloatValue = false;
            this.repositoryItemSpinEdit2.Mask.BeepOnError = true;
            this.repositoryItemSpinEdit2.Mask.EditMask = "(\\d{1,7})";
            this.repositoryItemSpinEdit2.Mask.IgnoreMaskBlank = false;
            this.repositoryItemSpinEdit2.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemSpinEdit2.Mask.ShowPlaceHolders = false;
            this.repositoryItemSpinEdit2.MaxLength = 7;
            this.repositoryItemSpinEdit2.MaxValue = new decimal(new int[] {
            9000000,
            0,
            0,
            0});
            this.repositoryItemSpinEdit2.Name = "repositoryItemSpinEdit2";
            // 
            // DecEfectBindingSource
            // 
            this.DecEfectBindingSource.DataSource = typeof(CajaComun.Datos.DeclaracionEfectivo);
            this.DecEfectBindingSource.ListChanged += new System.ComponentModel.ListChangedEventHandler(this.DecEfectBindingSource_ListChanged);
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 30;
            // 
            // AceptarButton
            // 
            this.AceptarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.AceptarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.AceptarButton.Location = new System.Drawing.Point(677, 558);
            this.AceptarButton.Name = "AceptarButton";
            // 
            // 
            // 
            this.AceptarButton.RootElement.ApplyShapeToControl = true;
            this.AceptarButton.Size = new System.Drawing.Size(115, 36);
            this.AceptarButton.TabIndex = 3;
            this.AceptarButton.Tag = "2";
            this.AceptarButton.Text = "&Imprimir";
            this.AceptarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AceptarButton.ThemeName = "TelerikMetro";
            this.AceptarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.AceptarButton.Click += new System.EventHandler(this.AceptarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.print_24x24;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Text = "&Imprimir";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.AceptarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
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
            this.radTitleBar1.TabIndex = 24;
            this.radTitleBar1.TabStop = false;
            this.radTitleBar1.Text = "Declaración de Efectivo";
            this.radTitleBar1.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.radTitleBar1.GetChildAt(0))).Text = "Declaración de Efectivo";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.ForestGreen;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.Green;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.DarkGreen;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.LimeGreen;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(0))).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radTitleBar1.GetChildAt(0).GetChildAt(2).GetChildAt(2))).Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // 
            // DecEfectGridView
            // 
            this.DecEfectGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DecEfectGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.DecEfectGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(228)))), ((int)(((byte)(206)))));
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DecEfectGridView.Appearance.Empty.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite;
            this.DecEfectGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DecEfectGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DecEfectGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(123)))), ((int)(((byte)(93)))));
            this.DecEfectGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DecEfectGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DecEfectGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(33)))), ((int)(((byte)(3)))));
            this.DecEfectGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DecEfectGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DecEfectGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DecEfectGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.DecEfectGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(81)))), ((int)(((byte)(30)))));
            this.DecEfectGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.DecEfectGridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(201)))), ((int)(((byte)(150)))));
            this.DecEfectGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DecEfectGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.DecEfectGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 15F);
            this.DecEfectGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.DecEfectGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.DecEfectGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.DecEfectGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DecEfectGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.DecEfectGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(63)))), ((int)(((byte)(33)))));
            this.DecEfectGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.DecEfectGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.DecEfectGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.DecEfectGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 13F);
            this.DecEfectGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.DecEfectGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.GroupRow.Options.UseFont = true;
            this.DecEfectGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.DecEfectGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.DecEfectGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.DecEfectGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.DecEfectGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DecEfectGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.DecEfectGridView.Appearance.OddRow.BackColor2 = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.DecEfectGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(229)))));
            this.DecEfectGridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.DecEfectGridView.Appearance.Preview.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.Preview.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DecEfectGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.DecEfectGridView.Appearance.Row.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.Row.Options.UseFont = true;
            this.DecEfectGridView.Appearance.Row.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DecEfectGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(161)))), ((int)(((byte)(110)))));
            this.DecEfectGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.DecEfectGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.DecEfectGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.DecEfectGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DecEfectGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.DecEfectGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMoneda,
            this.colMonedaAbreviatura,
            this.colBilleteMenudo,
            this.colValor,
            this.colCantidad,
            this.colImporte,
            this.colIndice,
            this.colImporteTasa});
            this.DecEfectGridView.GridControl = this.DecEfectGridControl;
            this.DecEfectGridView.GroupCount = 1;
            this.DecEfectGridView.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Importe", this.colImporte, "{0:# ### ##0.00}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "colImporteTasa", this.colImporteTasa, "{0:# ### ##0.00}")});
            this.DecEfectGridView.Name = "DecEfectGridView";
            this.DecEfectGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.DecEfectGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.DecEfectGridView.OptionsCustomization.AllowSort = false;
            this.DecEfectGridView.OptionsDetail.EnableMasterViewMode = false;
            this.DecEfectGridView.OptionsMenu.EnableColumnMenu = false;
            this.DecEfectGridView.OptionsMenu.EnableFooterMenu = false;
            this.DecEfectGridView.OptionsMenu.EnableGroupPanelMenu = false;
            this.DecEfectGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.DecEfectGridView.OptionsNavigation.UseTabKey = false;
            this.DecEfectGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.DecEfectGridView.OptionsView.EnableAppearanceOddRow = true;
            this.DecEfectGridView.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleAlways;
            this.DecEfectGridView.OptionsView.RowAutoHeight = true;
            this.DecEfectGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.DecEfectGridView.OptionsView.ShowFooter = true;
            this.DecEfectGridView.OptionsView.ShowGroupPanel = false;
            this.DecEfectGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colMoneda, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.DecEfectGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.DecEfectGridView_RowUpdated);
            // 
            // colMoneda
            // 
            this.colMoneda.Caption = "Moneda";
            this.colMoneda.FieldName = "colMoneda";
            this.colMoneda.Name = "colMoneda";
            this.colMoneda.UnboundExpression = "[MonedaBilleteMenudo.TipoMoneda.Abreviatura] + \'.  Indice Conversión: \'  + [Moned" +
    "aBilleteMenudo.TipoMoneda.IndiceConversion]";
            this.colMoneda.UnboundType = DevExpress.Data.UnboundColumnType.String;
            this.colMoneda.Visible = true;
            this.colMoneda.VisibleIndex = 0;
            // 
            // colMonedaAbreviatura
            // 
            this.colMonedaAbreviatura.Caption = "MonedaAbreviatura";
            this.colMonedaAbreviatura.FieldName = "MonedaBilleteMenudo.TipoMoneda.Abreviatura";
            this.colMonedaAbreviatura.Name = "colMonedaAbreviatura";
            this.colMonedaAbreviatura.OptionsColumn.AllowEdit = false;
            this.colMonedaAbreviatura.OptionsColumn.AllowFocus = false;
            this.colMonedaAbreviatura.ToolTip = "Tipo de Moneda";
            this.colMonedaAbreviatura.Width = 84;
            // 
            // colBilleteMenudo
            // 
            this.colBilleteMenudo.Caption = "Billete / Menudo";
            this.colBilleteMenudo.FieldName = "MonedaBilleteMenudo.TipoBilleteMenudo.Nombre";
            this.colBilleteMenudo.Name = "colBilleteMenudo";
            this.colBilleteMenudo.OptionsColumn.AllowEdit = false;
            this.colBilleteMenudo.OptionsColumn.AllowFocus = false;
            this.colBilleteMenudo.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colBilleteMenudo.Visible = true;
            this.colBilleteMenudo.VisibleIndex = 0;
            this.colBilleteMenudo.Width = 390;
            // 
            // colValor
            // 
            this.colValor.AppearanceHeader.Options.UseTextOptions = true;
            this.colValor.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colValor.Caption = "Valor";
            this.colValor.DisplayFormat.FormatString = "0.00";
            this.colValor.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colValor.FieldName = "MonedaBilleteMenudo.TipoBilleteMenudo.Valor";
            this.colValor.Name = "colValor";
            this.colValor.OptionsColumn.AllowEdit = false;
            this.colValor.OptionsColumn.AllowFocus = false;
            this.colValor.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colValor.OptionsColumn.FixedWidth = true;
            this.colValor.Visible = true;
            this.colValor.VisibleIndex = 1;
            this.colValor.Width = 108;
            // 
            // colCantidad
            // 
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.ColumnEdit = this.repositoryItemSpinEdit2;
            this.colCantidad.DisplayFormat.FormatString = "# ### ##0.00";
            this.colCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.FieldName = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colCantidad.OptionsColumn.FixedWidth = true;
            this.colCantidad.ToolTip = "Cantidad del Billete o Menudo";
            this.colCantidad.Visible = true;
            this.colCantidad.VisibleIndex = 2;
            this.colCantidad.Width = 116;
            // 
            // colImporte
            // 
            this.colImporte.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporte.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporte.Caption = "Importe";
            this.colImporte.DisplayFormat.FormatString = "# ### ##0.00";
            this.colImporte.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporte.FieldName = "Importe";
            this.colImporte.Name = "colImporte";
            this.colImporte.OptionsColumn.AllowEdit = false;
            this.colImporte.OptionsColumn.AllowFocus = false;
            this.colImporte.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colImporte.UnboundExpression = "[MonedaBilleteMenudo.TipoBilleteMenudo.Valor]*[Cantidad]";
            this.colImporte.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporte.Visible = true;
            this.colImporte.VisibleIndex = 3;
            this.colImporte.Width = 104;
            // 
            // colIndice
            // 
            this.colIndice.Caption = "Indice";
            this.colIndice.FieldName = "MonedaBilleteMenudo.TipoMoneda.IndiceConversion";
            this.colIndice.Name = "colIndice";
            // 
            // colImporteTasa
            // 
            this.colImporteTasa.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteTasa.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporteTasa.Caption = "Importe Tasa";
            this.colImporteTasa.DisplayFormat.FormatString = "# ### ##0.00";
            this.colImporteTasa.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteTasa.FieldName = "colImporteTasa";
            this.colImporteTasa.Name = "colImporteTasa";
            this.colImporteTasa.OptionsColumn.AllowEdit = false;
            this.colImporteTasa.OptionsColumn.AllowFocus = false;
            this.colImporteTasa.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colImporteTasa.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "colImporteTasa", "{0:# ### ##0.00}")});
            this.colImporteTasa.ToolTip = "Importe según Tasa de Conversión";
            this.colImporteTasa.UnboundExpression = "[Importe] * [MonedaBilleteMenudo.TipoMoneda.IndiceConversion]";
            this.colImporteTasa.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporteTasa.Visible = true;
            this.colImporteTasa.VisibleIndex = 4;
            this.colImporteTasa.Width = 104;
            // 
            // DecEfectGridControl
            // 
            this.DecEfectGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DecEfectGridControl.DataSource = this.DecEfectBindingSource;
            this.DecEfectGridControl.Location = new System.Drawing.Point(5, 35);
            this.DecEfectGridControl.MainView = this.DecEfectGridView;
            this.DecEfectGridControl.Name = "DecEfectGridControl";
            this.DecEfectGridControl.ShowOnlyPredefinedDetails = true;
            this.DecEfectGridControl.Size = new System.Drawing.Size(795, 435);
            this.DecEfectGridControl.TabIndex = 1;
            this.DecEfectGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.DecEfectGridView});
            this.DecEfectGridControl.Enter += new System.EventHandler(this.DecEfectGridControl_Enter);
            // 
            // LimpiarButton
            // 
            this.LimpiarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.LimpiarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LimpiarButton.Image = global::Caja.Properties.Resources.Refresh_32x32;
            this.LimpiarButton.Location = new System.Drawing.Point(677, 492);
            this.LimpiarButton.Name = "LimpiarButton";
            // 
            // 
            // 
            this.LimpiarButton.RootElement.ApplyShapeToControl = true;
            this.LimpiarButton.Size = new System.Drawing.Size(115, 36);
            this.LimpiarButton.TabIndex = 25;
            this.LimpiarButton.Tag = "1";
            this.LimpiarButton.Text = "&Limpiar";
            this.LimpiarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.LimpiarButton.ThemeName = "TelerikMetro";
            this.LimpiarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.LimpiarButton.Click += new System.EventHandler(this.LimpiarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.LimpiarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.Refresh_32x32;
            ((Telerik.WinControls.UI.RadButtonElement)(this.LimpiarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.LimpiarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.LimpiarButton.GetChildAt(0))).Text = "&Limpiar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.LimpiarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // FondoTextEdit
            // 
            this.FondoTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.FondoTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.FondoTextEdit.Enabled = false;
            this.FondoTextEdit.Location = new System.Drawing.Point(5, 498);
            this.FondoTextEdit.Name = "FondoTextEdit";
            this.FondoTextEdit.Properties.AllowFocused = false;
            this.FondoTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.FondoTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.FondoTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.FondoTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.FondoTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.FondoTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.FondoTextEdit.Properties.AutoHeight = false;
            this.FondoTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.FondoTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.FondoTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.FondoTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.FondoTextEdit.Properties.ReadOnly = true;
            this.FondoTextEdit.Size = new System.Drawing.Size(140, 30);
            this.FondoTextEdit.TabIndex = 26;
            this.FondoTextEdit.TabStop = false;
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Location = new System.Drawing.Point(5, 476);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(132, 21);
            this.labelControl1.TabIndex = 27;
            this.labelControl1.Text = "Fondo p/ Cambio:";
            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl2.Location = new System.Drawing.Point(5, 541);
            this.labelControl2.LookAndFeel.SkinName = "High Contrast";
            this.labelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(100, 21);
            this.labelControl2.TabIndex = 29;
            this.labelControl2.Text = "Extracciones:";
            // 
            // ExtraccionesTextEdit
            // 
            this.ExtraccionesTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ExtraccionesTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ExtraccionesTextEdit.Enabled = false;
            this.ExtraccionesTextEdit.Location = new System.Drawing.Point(5, 564);
            this.ExtraccionesTextEdit.Name = "ExtraccionesTextEdit";
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.ExtraccionesTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.ExtraccionesTextEdit.Properties.AutoHeight = false;
            this.ExtraccionesTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.ExtraccionesTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.ExtraccionesTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.ExtraccionesTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ExtraccionesTextEdit.Properties.ReadOnly = true;
            this.ExtraccionesTextEdit.Size = new System.Drawing.Size(140, 30);
            this.ExtraccionesTextEdit.TabIndex = 28;
            this.ExtraccionesTextEdit.TabStop = false;
            // 
            // labelControl3
            // 
            this.labelControl3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl3.Location = new System.Drawing.Point(163, 476);
            this.labelControl3.LookAndFeel.SkinName = "High Contrast";
            this.labelControl3.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(144, 21);
            this.labelControl3.TabIndex = 31;
            this.labelControl3.Text = "Efectivo Ingresado:";
            // 
            // EfectivoTextEdit
            // 
            this.EfectivoTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EfectivoTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.EfectivoTextEdit.Enabled = false;
            this.EfectivoTextEdit.Location = new System.Drawing.Point(163, 498);
            this.EfectivoTextEdit.Name = "EfectivoTextEdit";
            this.EfectivoTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.EfectivoTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.EfectivoTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.EfectivoTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.EfectivoTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.EfectivoTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.EfectivoTextEdit.Properties.AutoHeight = false;
            this.EfectivoTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.EfectivoTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.EfectivoTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.EfectivoTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.EfectivoTextEdit.Properties.ReadOnly = true;
            this.EfectivoTextEdit.Size = new System.Drawing.Size(140, 30);
            this.EfectivoTextEdit.TabIndex = 30;
            this.EfectivoTextEdit.TabStop = false;
            // 
            // labelControl4
            // 
            this.labelControl4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl4.Location = new System.Drawing.Point(163, 541);
            this.labelControl4.LookAndFeel.SkinName = "High Contrast";
            this.labelControl4.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(93, 21);
            this.labelControl4.TabIndex = 33;
            this.labelControl4.Text = "Descuentos:";
            // 
            // DescuentosTextEdit
            // 
            this.DescuentosTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DescuentosTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.DescuentosTextEdit.Enabled = false;
            this.DescuentosTextEdit.Location = new System.Drawing.Point(163, 564);
            this.DescuentosTextEdit.Name = "DescuentosTextEdit";
            this.DescuentosTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.DescuentosTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.DescuentosTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.DescuentosTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.DescuentosTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.DescuentosTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.DescuentosTextEdit.Properties.AutoHeight = false;
            this.DescuentosTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.DescuentosTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.DescuentosTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.DescuentosTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.DescuentosTextEdit.Properties.ReadOnly = true;
            this.DescuentosTextEdit.Size = new System.Drawing.Size(140, 30);
            this.DescuentosTextEdit.TabIndex = 32;
            this.DescuentosTextEdit.TabStop = false;
            // 
            // PropinaLabelControl
            // 
            this.PropinaLabelControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.PropinaLabelControl.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.PropinaLabelControl.Location = new System.Drawing.Point(321, 476);
            this.PropinaLabelControl.LookAndFeel.SkinName = "High Contrast";
            this.PropinaLabelControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.PropinaLabelControl.Name = "PropinaLabelControl";
            this.PropinaLabelControl.Size = new System.Drawing.Size(61, 21);
            this.PropinaLabelControl.TabIndex = 35;
            this.PropinaLabelControl.Text = "Propina:";
            // 
            // PropinaTextEdit
            // 
            this.PropinaTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.PropinaTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.PropinaTextEdit.Enabled = false;
            this.PropinaTextEdit.Location = new System.Drawing.Point(321, 498);
            this.PropinaTextEdit.Name = "PropinaTextEdit";
            this.PropinaTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.PropinaTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.PropinaTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.PropinaTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.PropinaTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.PropinaTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.PropinaTextEdit.Properties.AutoHeight = false;
            this.PropinaTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.PropinaTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.PropinaTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.PropinaTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.PropinaTextEdit.Properties.ReadOnly = true;
            this.PropinaTextEdit.Size = new System.Drawing.Size(140, 30);
            this.PropinaTextEdit.TabIndex = 34;
            this.PropinaTextEdit.TabStop = false;
            // 
            // labelControl6
            // 
            this.labelControl6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl6.Appearance.ForeColor = System.Drawing.Color.Yellow;
            this.labelControl6.Location = new System.Drawing.Point(321, 541);
            this.labelControl6.LookAndFeel.SkinName = "High Contrast";
            this.labelControl6.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(126, 21);
            this.labelControl6.TabIndex = 37;
            this.labelControl6.Text = "Efectivo en Caja:";
            // 
            // EfectivoEnCajaTtextEdit
            // 
            this.EfectivoEnCajaTtextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EfectivoEnCajaTtextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.EfectivoEnCajaTtextEdit.Enabled = false;
            this.EfectivoEnCajaTtextEdit.Location = new System.Drawing.Point(321, 564);
            this.EfectivoEnCajaTtextEdit.Name = "EfectivoEnCajaTtextEdit";
            this.EfectivoEnCajaTtextEdit.Properties.AllowFocused = false;
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.EfectivoEnCajaTtextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.EfectivoEnCajaTtextEdit.Properties.AutoHeight = false;
            this.EfectivoEnCajaTtextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.EfectivoEnCajaTtextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.EfectivoEnCajaTtextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.EfectivoEnCajaTtextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.EfectivoEnCajaTtextEdit.Properties.ReadOnly = true;
            this.EfectivoEnCajaTtextEdit.Size = new System.Drawing.Size(140, 30);
            this.EfectivoEnCajaTtextEdit.TabIndex = 36;
            this.EfectivoEnCajaTtextEdit.TabStop = false;
            // 
            // labelControl7
            // 
            this.labelControl7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.labelControl7.Location = new System.Drawing.Point(480, 541);
            this.labelControl7.LookAndFeel.SkinName = "High Contrast";
            this.labelControl7.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(81, 21);
            this.labelControl7.TabIndex = 39;
            this.labelControl7.Text = "Diferencia:";
            // 
            // DiferenciaTextEdit
            // 
            this.DiferenciaTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DiferenciaTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.DiferenciaTextEdit.Enabled = false;
            this.DiferenciaTextEdit.Location = new System.Drawing.Point(480, 564);
            this.DiferenciaTextEdit.Name = "DiferenciaTextEdit";
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.DiferenciaTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.DiferenciaTextEdit.Properties.AutoHeight = false;
            this.DiferenciaTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.DiferenciaTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.DiferenciaTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.DiferenciaTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.DiferenciaTextEdit.Properties.ReadOnly = true;
            this.DiferenciaTextEdit.Size = new System.Drawing.Size(140, 30);
            this.DiferenciaTextEdit.TabIndex = 38;
            this.DiferenciaTextEdit.TabStop = false;
            // 
            // labelControl5
            // 
            this.labelControl5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl5.Location = new System.Drawing.Point(480, 476);
            this.labelControl5.LookAndFeel.SkinName = "High Contrast";
            this.labelControl5.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(108, 21);
            this.labelControl5.TabIndex = 41;
            this.labelControl5.Text = "Efectivo Total:";
            // 
            // EfectivoTotalTextEdit
            // 
            this.EfectivoTotalTextEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EfectivoTotalTextEdit.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.EfectivoTotalTextEdit.Enabled = false;
            this.EfectivoTotalTextEdit.Location = new System.Drawing.Point(480, 498);
            this.EfectivoTotalTextEdit.Name = "EfectivoTotalTextEdit";
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 14F);
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.Options.UseTextOptions = true;
            this.EfectivoTotalTextEdit.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.EfectivoTotalTextEdit.Properties.AutoHeight = false;
            this.EfectivoTotalTextEdit.Properties.DisplayFormat.FormatString = "# ### ### ##0.00";
            this.EfectivoTotalTextEdit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.EfectivoTotalTextEdit.Properties.LookAndFeel.SkinName = "Springtime";
            this.EfectivoTotalTextEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.EfectivoTotalTextEdit.Properties.ReadOnly = true;
            this.EfectivoTotalTextEdit.Size = new System.Drawing.Size(140, 30);
            this.EfectivoTotalTextEdit.TabIndex = 40;
            this.EfectivoTotalTextEdit.TabStop = false;
            // 
            // DeclaracionEfectivos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.ForestGreen;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.EfectivoTotalTextEdit);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.DiferenciaTextEdit);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.EfectivoEnCajaTtextEdit);
            this.Controls.Add(this.PropinaLabelControl);
            this.Controls.Add(this.PropinaTextEdit);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.DescuentosTextEdit);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.EfectivoTextEdit);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.ExtraccionesTextEdit);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.FondoTextEdit);
            this.Controls.Add(this.LimpiarButton);
            this.Controls.Add(this.radTitleBar1);
            this.Controls.Add(this.AceptarButton);
            this.Controls.Add(this.DecEfectGridControl);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DeclaracionEfectivos";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Declaración de Efectivo";
            this.Load += new System.EventHandler(this.DeclaracionEfectivos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecEfectGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LimpiarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FondoTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExtraccionesTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DescuentosTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PropinaTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoEnCajaTtextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DiferenciaTextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EfectivoTotalTextEdit.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource DecEfectBindingSource;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadButton AceptarButton;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit2;
        private Telerik.WinControls.RoundRectShape roundRectShapeTitle;
        private Telerik.WinControls.UI.RadTitleBar radTitleBar1;
        private DevExpress.XtraGrid.Views.Grid.GridView DecEfectGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colMonedaAbreviatura;
        private DevExpress.XtraGrid.Columns.GridColumn colBilleteMenudo;
        private DevExpress.XtraGrid.Columns.GridColumn colValor;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidad;
        private DevExpress.XtraGrid.GridControl DecEfectGridControl;
        private DevExpress.XtraGrid.Columns.GridColumn colImporte;
        private DevExpress.XtraGrid.Columns.GridColumn colIndice;
        private DevExpress.XtraGrid.Columns.GridColumn colImporteTasa;
        private DevExpress.XtraGrid.Columns.GridColumn colMoneda;
        private Telerik.WinControls.UI.RadButton LimpiarButton;
        private DevExpress.XtraEditors.TextEdit FondoTextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit ExtraccionesTextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit EfectivoTextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit DescuentosTextEdit;
        private DevExpress.XtraEditors.LabelControl PropinaLabelControl;
        private DevExpress.XtraEditors.TextEdit PropinaTextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit EfectivoEnCajaTtextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit DiferenciaTextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.TextEdit EfectivoTotalTextEdit;
    }
}
