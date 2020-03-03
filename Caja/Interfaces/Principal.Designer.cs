using Caja.Controles;

namespace Caja.Interfaces
{
    partial class Principal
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
            Telerik.WinControls.UI.GridViewComboBoxColumn gridViewComboBoxColumn1 = new Telerik.WinControls.UI.GridViewComboBoxColumn();
            Telerik.WinControls.UI.GridViewComboBoxColumn gridViewComboBoxColumn2 = new Telerik.WinControls.UI.GridViewComboBoxColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn1 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.MenugridViewTemplate = new Telerik.WinControls.UI.GridViewTemplate();
            this.CajaTitleBar = new Telerik.WinControls.UI.RadTitleBar();
            this.radButtonSalir = new Telerik.WinControls.UI.RadButton();
            this.CajaEllipseShape = new Telerik.WinControls.EllipseShape();
            this.CajaLabel = new System.Windows.Forms.Label();
            this.FechaInicioTurnoLabel = new System.Windows.Forms.Label();
            this.NombreUsuariolabel = new System.Windows.Forms.Label();
            this.CajaDesktopAlert = new Telerik.WinControls.UI.RadDesktopAlert(this.components);
            this.CajaMenu = new Telerik.WinControls.UI.RadMenu();
            this.CajaToolTipController = new DevExpress.Utils.ToolTipController(this.components);
            this.CajaPrintingSystem = new DevExpress.XtraPrinting.PrintingSystem(this.components);
            this.documentManager1 = new DevExpress.XtraBars.Docking2010.DocumentManager(this.components);
            this.CajaTabbedView = new DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView(this.components);
            this.CajaPrintableComponentLink = new DevExpress.XtraPrinting.PrintableComponentLink(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.MenugridViewTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaTitleBar)).BeginInit();
            this.CajaTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radButtonSalir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaTabbedView)).BeginInit();
            this.SuspendLayout();
            // 
            // MenugridViewTemplate
            // 
            this.MenugridViewTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.MenugridViewTemplate.AllowColumnChooser = false;
            this.MenugridViewTemplate.AllowDragToGroup = false;
            this.MenugridViewTemplate.AutoGenerateColumns = false;
            this.MenugridViewTemplate.Caption = "Permisos del Usuario";
            gridViewComboBoxColumn1.DataType = typeof(int);
            gridViewComboBoxColumn1.DisplayMember = "Value";
            gridViewComboBoxColumn1.EnableExpressionEditor = false;
            gridViewComboBoxColumn1.FieldName = "Menu";
            gridViewComboBoxColumn1.HeaderText = "Menu";
            gridViewComboBoxColumn1.Name = "Menu";
            gridViewComboBoxColumn1.ValueMember = "Key";
            gridViewComboBoxColumn1.Width = 250;
            gridViewComboBoxColumn2.DataType = typeof(int);
            gridViewComboBoxColumn2.DisplayMember = "Value";
            gridViewComboBoxColumn2.EnableExpressionEditor = false;
            gridViewComboBoxColumn2.FieldName = "EstadoRegistro";
            gridViewComboBoxColumn2.HeaderText = "Estado";
            gridViewComboBoxColumn2.IsVisible = false;
            gridViewComboBoxColumn2.Name = "EstadoMenu";
            gridViewComboBoxColumn2.ValueMember = "Key";
            gridViewComboBoxColumn2.Width = 80;
            gridViewDecimalColumn1.DataType = typeof(int);
            gridViewDecimalColumn1.EnableExpressionEditor = false;
            gridViewDecimalColumn1.FieldName = "UsuarioId";
            gridViewDecimalColumn1.HeaderText = "UsuarioId";
            gridViewDecimalColumn1.IsVisible = false;
            gridViewDecimalColumn1.Name = "UsuarioId";
            this.MenugridViewTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewComboBoxColumn1,
            gridViewComboBoxColumn2,
            gridViewDecimalColumn1});
            this.MenugridViewTemplate.EnableAlternatingRowColor = true;
            this.MenugridViewTemplate.EnableGrouping = false;
            this.MenugridViewTemplate.ViewDefinition = tableViewDefinition1;
            // 
            // CajaTitleBar
            // 
            this.CajaTitleBar.AllowResize = false;
            this.CajaTitleBar.Controls.Add(this.radButtonSalir);
            this.CajaTitleBar.Controls.Add(this.CajaLabel);
            this.CajaTitleBar.Controls.Add(this.FechaInicioTurnoLabel);
            this.CajaTitleBar.Controls.Add(this.NombreUsuariolabel);
            this.CajaTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.CajaTitleBar.Location = new System.Drawing.Point(0, 0);
            this.CajaTitleBar.Name = "CajaTitleBar";
            // 
            // 
            // 
            this.CajaTitleBar.RootElement.ApplyShapeToControl = false;
            this.CajaTitleBar.RootElement.AutoSize = true;
            this.CajaTitleBar.RootElement.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.FitToAvailableSize;
            this.CajaTitleBar.RootElement.AutoToolTip = true;
            this.CajaTitleBar.RootElement.ShouldPaint = false;
            this.CajaTitleBar.RootElement.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            this.CajaTitleBar.Size = new System.Drawing.Size(1024, 54);
            this.CajaTitleBar.TabIndex = 1;
            this.CajaTitleBar.TabStop = false;
            this.CajaTitleBar.Text = "Punto de Venta";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.CajaTitleBar.GetChildAt(0))).Text = "Punto de Venta";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(1))).LeftColor = System.Drawing.Color.Transparent;
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(1))).TopColor = System.Drawing.Color.Transparent;
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(1))).RightColor = System.Drawing.Color.Transparent;
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(1))).BottomShadowColor = System.Drawing.Color.Transparent;
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(1))).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(0))).ScaleSize = new System.Drawing.Size(80, 40);
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(0))).ImageScaling = Telerik.WinControls.Enumerations.ImageScaling.SizeToFit;
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(0))).AutoSize = true;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(1))).Visibility = Telerik.WinControls.ElementVisibility.Visible;
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(1).GetChildAt(1).GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Collapsed;
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(2).GetChildAt(1).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(3))).Visibility = Telerik.WinControls.ElementVisibility.Collapsed;
            ((Telerik.WinControls.Primitives.ImagePrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(3).GetChildAt(1).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            ((Telerik.WinControls.Primitives.TitleBarTextPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(2))).TextWrap = true;
            ((Telerik.WinControls.Primitives.TitleBarTextPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(2))).LineLimit = true;
            ((Telerik.WinControls.Primitives.TitleBarTextPrimitive)(this.CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(2))).Font = new System.Drawing.Font("Segoe UI", 15F);
            // 
            // radButtonSalir
            // 
            this.radButtonSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.radButtonSalir.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.radButtonSalir.Location = new System.Drawing.Point(935, 3);
            this.radButtonSalir.Name = "radButtonSalir";
            // 
            // 
            // 
            this.radButtonSalir.RootElement.ApplyShapeToControl = true;
            this.radButtonSalir.RootElement.Shape = this.CajaEllipseShape;
            this.radButtonSalir.Size = new System.Drawing.Size(43, 46);
            this.radButtonSalir.TabIndex = 0;
            this.radButtonSalir.Text = "&Salir";
            this.radButtonSalir.Click += new System.EventHandler(this.radButtonSalir_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.radButtonSalir.GetChildAt(0))).Text = "&Salir";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.radButtonSalir.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // CajaEllipseShape
            // 
            this.CajaEllipseShape.IsRightToLeft = false;
            // 
            // CajaLabel
            // 
            this.CajaLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CajaLabel.BackColor = System.Drawing.Color.Transparent;
            this.CajaLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.CajaLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.CajaLabel.Location = new System.Drawing.Point(240, 25);
            this.CajaLabel.Name = "CajaLabel";
            this.CajaLabel.Size = new System.Drawing.Size(241, 24);
            this.CajaLabel.TabIndex = 4;
            this.CajaLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FechaInicioTurnoLabel
            // 
            this.FechaInicioTurnoLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.FechaInicioTurnoLabel.BackColor = System.Drawing.Color.Transparent;
            this.FechaInicioTurnoLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.FechaInicioTurnoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.FechaInicioTurnoLabel.Location = new System.Drawing.Point(295, 1);
            this.FechaInicioTurnoLabel.Name = "FechaInicioTurnoLabel";
            this.FechaInicioTurnoLabel.Size = new System.Drawing.Size(632, 24);
            this.FechaInicioTurnoLabel.TabIndex = 3;
            this.FechaInicioTurnoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // NombreUsuariolabel
            // 
            this.NombreUsuariolabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.NombreUsuariolabel.BackColor = System.Drawing.Color.Transparent;
            this.NombreUsuariolabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.NombreUsuariolabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.NombreUsuariolabel.Location = new System.Drawing.Point(447, 25);
            this.NombreUsuariolabel.Name = "NombreUsuariolabel";
            this.NombreUsuariolabel.Size = new System.Drawing.Size(480, 24);
            this.NombreUsuariolabel.TabIndex = 2;
            this.NombreUsuariolabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CajaDesktopAlert
            // 
            this.CajaDesktopAlert.AutoCloseDelay = 5;
            this.CajaDesktopAlert.FadeAnimationSpeed = 5;
            this.CajaDesktopAlert.FixedSize = new System.Drawing.Size(450, 100);
            this.CajaDesktopAlert.Opacity = 1F;
            this.CajaDesktopAlert.PopupAnimation = false;
            this.CajaDesktopAlert.PopupAnimationFrames = 10;
            this.CajaDesktopAlert.ScreenPosition = Telerik.WinControls.UI.AlertScreenPosition.TopCenter;
            this.CajaDesktopAlert.ShowOptionsButton = false;
            this.CajaDesktopAlert.ShowPinButton = false;
            // 
            // CajaMenu
            // 
            this.CajaMenu.AllItemsEqualHeight = true;
            this.CajaMenu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.CajaMenu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CajaMenu.IsMainMenu = false;
            this.CajaMenu.Location = new System.Drawing.Point(0, 741);
            this.CajaMenu.Name = "CajaMenu";
            this.CajaMenu.Padding = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.CajaMenu.Size = new System.Drawing.Size(1024, 27);
            this.CajaMenu.StretchItems = true;
            this.CajaMenu.TabIndex = 0;
            // 
            // CajaToolTipController
            // 
            this.CajaToolTipController.AllowHtmlText = true;
            this.CajaToolTipController.Rounded = true;
            this.CajaToolTipController.ShowBeak = true;
            this.CajaToolTipController.GetActiveObjectInfo += new DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventHandler(this.CajaToolTipController_GetActiveObjectInfo);
            // 
            // CajaPrintingSystem
            // 
            this.CajaPrintingSystem.Links.AddRange(new object[] {
            this.CajaPrintableComponentLink});
            // 
            // documentManager1
            // 
            this.documentManager1.MdiParent = this;
            this.documentManager1.View = this.CajaTabbedView;
            this.documentManager1.ViewCollection.AddRange(new DevExpress.XtraBars.Docking2010.Views.BaseView[] {
            this.CajaTabbedView});
            // 
            // CajaTabbedView
            // 
            this.CajaTabbedView.DocumentGroupProperties.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Left;
            this.CajaTabbedView.DocumentGroupProperties.ShowDocumentSelectorButton = false;
            this.CajaTabbedView.DocumentProperties.AllowDock = false;
            this.CajaTabbedView.DocumentProperties.AllowFloat = false;
            // 
            // CajaPrintableComponentLink
            // 
            this.CajaPrintableComponentLink.Margins = new System.Drawing.Printing.Margins(100, 40, 70, 60);
            this.CajaPrintableComponentLink.PageHeaderFooter = new DevExpress.XtraPrinting.PageHeaderFooter(new DevExpress.XtraPrinting.PageHeaderArea(new string[0], new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))), DevExpress.XtraPrinting.BrickAlignment.Near), new DevExpress.XtraPrinting.PageFooterArea(new string[0], new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))), DevExpress.XtraPrinting.BrickAlignment.Near));
            this.CajaPrintableComponentLink.PrintingSystemBase = this.CajaPrintingSystem;
            // 
            // Principal
            // 
            this.AllowResize = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::Caja.Properties.Resources.FondoPantalla;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BorderColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.CajaMenu);
            this.Controls.Add(this.CajaTitleBar);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Principal";
            this.Text = "Punto de Venta";
            this.ThemeName = "VisualStudio2012Light";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Principal_FormClosing);
            this.Load += new System.EventHandler(this.Principal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MenugridViewTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaTitleBar)).EndInit();
            this.CajaTitleBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radButtonSalir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaTabbedView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadTitleBar CajaTitleBar;
        private Telerik.WinControls.UI.RadButton radButtonSalir;
        private Telerik.WinControls.UI.GridViewTemplate MenugridViewTemplate;
        private System.Windows.Forms.Label NombreUsuariolabel;
        private Telerik.WinControls.EllipseShape CajaEllipseShape;
        private Telerik.WinControls.UI.RadMenu CajaMenu;
        public DevExpress.Utils.ToolTipController CajaToolTipController;
        public DevExpress.XtraPrinting.PrintingSystem CajaPrintingSystem;
        public DevExpress.XtraPrinting.PrintableComponentLink CajaPrintableComponentLink;
        public System.Windows.Forms.Label FechaInicioTurnoLabel;
        public System.Windows.Forms.Label CajaLabel;
        private DevExpress.XtraBars.Docking2010.DocumentManager documentManager1;
        private DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView CajaTabbedView;
        public Telerik.WinControls.UI.RadDesktopAlert CajaDesktopAlert;
    }
}
