namespace Caja.Interfaces
{
    partial class DatosCliente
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DatosCliente));
            this.NestedRadGridView = new Telerik.WinControls.UI.MultiColumnComboGridView();
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.NombreTextBox = new DevExpress.XtraEditors.TextEdit();
            this.dxValidationProvider1 = new DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider(this.components);
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.tipoMovimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientePopupContainerEdit = new DevExpress.XtraEditors.PopupContainerEdit();
            this.Cliente = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIdentificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidadAcumulada = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoMovimiento = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.Notas = new DevExpress.XtraEditors.MemoEdit();
            this.AceptarButton = new DevExpress.XtraEditors.SimpleButton();
            this.CancelarButton = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NombreTextBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dxValidationProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientePopupContainerEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimiento.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Notas.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // NestedRadGridView
            // 
            this.NestedRadGridView.BackColor = System.Drawing.SystemColors.Window;
            this.NestedRadGridView.Cursor = System.Windows.Forms.Cursors.Default;
            this.NestedRadGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.NestedRadGridView.ForeColor = System.Drawing.SystemColors.ControlText;
            this.NestedRadGridView.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.NestedRadGridView.Location = new System.Drawing.Point(0, 0);
            // 
            // 
            // 
            this.NestedRadGridView.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.NestedRadGridView.Name = "NestedRadGridView";
            this.NestedRadGridView.ReadOnly = true;
            this.NestedRadGridView.ShowGroupPanel = false;
            this.NestedRadGridView.Size = new System.Drawing.Size(240, 150);
            this.NestedRadGridView.TabIndex = 0;
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataSource = typeof(CajaComun.Datos.ClienteSuministrador);
            // 
            // NombreTextBox
            // 
            this.NombreTextBox.EnterMoveNextControl = true;
            this.dxValidationProvider1.SetIconAlignment(this.NombreTextBox, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.NombreTextBox.Location = new System.Drawing.Point(42, 126);
            this.NombreTextBox.Name = "NombreTextBox";
            this.NombreTextBox.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreTextBox.Properties.Appearance.Options.UseFont = true;
            this.NombreTextBox.Properties.MaxLength = 50;
            this.NombreTextBox.Properties.ValidateOnEnterKey = true;
            this.NombreTextBox.Size = new System.Drawing.Size(387, 34);
            this.NombreTextBox.TabIndex = 1;
            this.NombreTextBox.ToolTip = "Nombre Identificativo para el Vale";
            // 
            // dxValidationProvider1
            // 
            this.dxValidationProvider1.ValidationMode = DevExpress.XtraEditors.DXErrorProvider.ValidationMode.Auto;
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 30;
            // 
            // tipoMovimientoBindingSource
            // 
            this.tipoMovimientoBindingSource.DataSource = typeof(CajaComun.Datos.TipoMovimiento);
            // 
            // clientePopupContainerEdit
            // 
            this.clientePopupContainerEdit.EnterMoveNextControl = true;
            this.clientePopupContainerEdit.Location = new System.Drawing.Point(42, 198);
            this.clientePopupContainerEdit.Name = "clientePopupContainerEdit";
            this.clientePopupContainerEdit.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clientePopupContainerEdit.Properties.Appearance.Options.UseFont = true;
            this.clientePopupContainerEdit.Properties.BeepOnError = true;
            this.clientePopupContainerEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.clientePopupContainerEdit.Properties.PopupSizeable = false;
            this.clientePopupContainerEdit.Properties.ShowPopupCloseButton = false;
            this.clientePopupContainerEdit.Properties.ValidateOnEnterKey = true;
            this.clientePopupContainerEdit.Size = new System.Drawing.Size(390, 34);
            this.clientePopupContainerEdit.TabIndex = 2;
            this.clientePopupContainerEdit.ToolTip = "Introducir datos del cliente";
            this.clientePopupContainerEdit.Visible = false;
            this.clientePopupContainerEdit.QueryDisplayText += new DevExpress.XtraEditors.Controls.QueryDisplayTextEventHandler(this.clientePopupContainerEdit_QueryDisplayText);
            this.clientePopupContainerEdit.BeforePopup += new System.EventHandler(this.clientePopupContainerEdit_BeforePopup);
            // 
            // Cliente
            // 
            this.Cliente.EditValue = "";
            this.Cliente.EnterMoveNextControl = true;
            this.Cliente.Location = new System.Drawing.Point(42, 198);
            this.Cliente.Name = "Cliente";
            this.Cliente.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cliente.Properties.Appearance.Options.UseFont = true;
            this.Cliente.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.Cliente.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.Cliente.Properties.DataSource = this.clienteBindingSource;
            this.Cliente.Properties.DisplayMember = "Nombre";
            this.Cliente.Properties.NullText = "";
            this.Cliente.Properties.PopupView = this.searchLookUpEdit1View;
            this.Cliente.Properties.ValueMember = "ClienteSuministradorId";
            this.Cliente.Size = new System.Drawing.Size(390, 34);
            this.Cliente.TabIndex = 2;
            this.Cliente.ToolTip = "Cliente Registrado";
            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIdentificacion,
            this.colNombre,
            this.colCantidadAcumulada});
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // colIdentificacion
            // 
            this.colIdentificacion.Caption = "Identificación";
            this.colIdentificacion.FieldName = "Identificacion";
            this.colIdentificacion.Name = "colIdentificacion";
            this.colIdentificacion.Visible = true;
            this.colIdentificacion.VisibleIndex = 0;
            // 
            // colNombre
            // 
            this.colNombre.Caption = "Nombre";
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 1;
            // 
            // colCantidadAcumulada
            // 
            this.colCantidadAcumulada.Caption = "Acumulado";
            this.colCantidadAcumulada.FieldName = "CantidadAcumulada";
            this.colCantidadAcumulada.Name = "colCantidadAcumulada";
            this.colCantidadAcumulada.Visible = true;
            this.colCantidadAcumulada.VisibleIndex = 2;
            // 
            // TipoMovimiento
            // 
            this.TipoMovimiento.EnterMoveNextControl = true;
            this.TipoMovimiento.Location = new System.Drawing.Point(42, 52);
            this.TipoMovimiento.Name = "TipoMovimiento";
            this.TipoMovimiento.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TipoMovimiento.Properties.Appearance.Options.UseFont = true;
            this.TipoMovimiento.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.TipoMovimiento.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoMovimiento.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Nombre")});
            this.TipoMovimiento.Properties.DataSource = this.tipoMovimientoBindingSource;
            this.TipoMovimiento.Properties.DisplayMember = "Nombre";
            this.TipoMovimiento.Properties.NullText = "";
            this.TipoMovimiento.Properties.ShowFooter = false;
            this.TipoMovimiento.Properties.ShowHeader = false;
            this.TipoMovimiento.Properties.ValueMember = "TipoMovimientoId";
            this.TipoMovimiento.Size = new System.Drawing.Size(387, 34);
            this.TipoMovimiento.TabIndex = 0;
            this.TipoMovimiento.ToolTip = "Tipo de Movimiento a realizar con el Vale";
            this.TipoMovimiento.EditValueChanged += new System.EventHandler(this.TipoMovimiento_EditValueChanged);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(42, 28);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(148, 25);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Tipo Movimiento:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(42, 102);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(114, 25);
            this.labelControl2.TabIndex = 10;
            this.labelControl2.Text = "Nombre Vale:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(42, 174);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(63, 25);
            this.labelControl3.TabIndex = 11;
            this.labelControl3.Text = "Cliente:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(42, 248);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(53, 25);
            this.labelControl4.TabIndex = 12;
            this.labelControl4.Text = "Notas:";
            // 
            // Notas
            // 
            this.Notas.EditValue = "";
            this.Notas.Location = new System.Drawing.Point(42, 270);
            this.Notas.Name = "Notas";
            this.Notas.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Notas.Properties.Appearance.Options.UseFont = true;
            this.Notas.Properties.MaxLength = 500;
            this.Notas.Properties.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.Notas.Size = new System.Drawing.Size(387, 96);
            this.Notas.TabIndex = 3;
            this.Notas.ToolTip = "Información adicional relacionada con el vale de venta. Nro de billete, direccion" +
    "es, etc.";
            // 
            // AceptarButton
            // 
            this.AceptarButton.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(241)))), ((int)(((byte)(252)))));
            this.AceptarButton.Appearance.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarButton.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.AceptarButton.Appearance.Options.UseBackColor = true;
            this.AceptarButton.Appearance.Options.UseFont = true;
            this.AceptarButton.Appearance.Options.UseForeColor = true;
            this.AceptarButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("AceptarButton.ImageOptions.Image")));
            this.AceptarButton.Location = new System.Drawing.Point(42, 396);
            this.AceptarButton.Name = "AceptarButton";
            this.AceptarButton.Size = new System.Drawing.Size(114, 35);
            this.AceptarButton.TabIndex = 4;
            this.AceptarButton.Text = "&Guardar";
            this.AceptarButton.ToolTip = "Guardar cambios y cerrar";
            this.AceptarButton.Click += new System.EventHandler(this.AceptarButton_Click);
            // 
            // CancelarButton
            // 
            this.CancelarButton.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(241)))), ((int)(((byte)(252)))));
            this.CancelarButton.Appearance.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.CancelarButton.Appearance.Options.UseBackColor = true;
            this.CancelarButton.Appearance.Options.UseFont = true;
            this.CancelarButton.Appearance.Options.UseForeColor = true;
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("CancelarButton.ImageOptions.Image")));
            this.CancelarButton.Location = new System.Drawing.Point(317, 396);
            this.CancelarButton.Name = "CancelarButton";
            this.CancelarButton.Size = new System.Drawing.Size(112, 35);
            this.CancelarButton.TabIndex = 5;
            this.CancelarButton.Text = "&Cancelar";
            this.CancelarButton.ToolTip = "Cancelar cambios";
            // 
            // DatosCliente
            // 
            this.AllowResize = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(471, 459);
            this.ControlBox = false;
            this.Controls.Add(this.CancelarButton);
            this.Controls.Add(this.AceptarButton);
            this.Controls.Add(this.Notas);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.TipoMovimiento);
            this.Controls.Add(this.Cliente);
            this.Controls.Add(this.clientePopupContainerEdit);
            this.Controls.Add(this.NombreTextBox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DatosCliente";
            this.Opacity = 0.95D;
            this.Shape = this.roundRectShape1;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.DatosCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NombreTextBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dxValidationProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientePopupContainerEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimiento.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Notas.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource clienteBindingSource;
        private DevExpress.XtraEditors.TextEdit NombreTextBox;
        private DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider dxValidationProvider1;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.MultiColumnComboGridView NestedRadGridView;
        private System.Windows.Forms.BindingSource tipoMovimientoBindingSource;
        private DevExpress.XtraEditors.PopupContainerEdit clientePopupContainerEdit;
        private DevExpress.XtraEditors.SearchLookUpEdit Cliente;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn colIdentificacion;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidadAcumulada;
        private DevExpress.XtraEditors.LookUpEdit TipoMovimiento;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.MemoEdit Notas;
        private DevExpress.XtraEditors.SimpleButton AceptarButton;
        private DevExpress.XtraEditors.SimpleButton CancelarButton;
    }
}
