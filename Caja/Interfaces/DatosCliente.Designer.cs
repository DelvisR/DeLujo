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
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn1 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn2 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.Data.FilterDescriptor filterDescriptor1 = new Telerik.WinControls.Data.FilterDescriptor();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            this.CancelarButton = new Telerik.WinControls.UI.RadButton();
            this.AceptarButton = new Telerik.WinControls.UI.RadButton();
            this.NotasTextBox = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.NestedRadGridView = new Telerik.WinControls.UI.MultiColumnComboGridView();
            this.ClienteMultiColumnComboBox = new Telerik.WinControls.UI.RadMultiColumnComboBox();
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.NombreTextBox = new DevExpress.XtraEditors.TextEdit();
            this.dxValidationProvider1 = new DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider(this.components);
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.tipoMovimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.TipoMovimientoDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotasTextBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox.EditorControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NombreTextBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dxValidationProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoDropDownList)).BeginInit();
            this.SuspendLayout();
            // 
            // CancelarButton
            // 
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Image = global::Caja.Properties.Resources.cancelar;
            this.CancelarButton.Location = new System.Drawing.Point(233, 367);
            this.CancelarButton.Name = "CancelarButton";
            // 
            // 
            // 
            this.CancelarButton.RootElement.ApplyShapeToControl = true;
            this.CancelarButton.Size = new System.Drawing.Size(110, 40);
            this.CancelarButton.TabIndex = 5;
            this.CancelarButton.Text = "&Cancelar";
            this.CancelarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelarButton.ThemeName = "TelerikMetro";
            this.CancelarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.cancelar;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Text = "&Cancelar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CancelarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // AceptarButton
            // 
            //this.AceptarButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.AceptarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarButton.Image = global::Caja.Properties.Resources.ok;
            this.AceptarButton.Location = new System.Drawing.Point(31, 367);
            this.AceptarButton.Name = "AceptarButton";
            // 
            // 
            // 
            this.AceptarButton.RootElement.ApplyShapeToControl = true;
            this.AceptarButton.Size = new System.Drawing.Size(108, 40);
            this.AceptarButton.TabIndex = 4;
            this.AceptarButton.Text = "&Guardar";
            this.AceptarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AceptarButton.ThemeName = "TelerikMetro";
            this.AceptarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.AceptarButton.Click += new System.EventHandler(this.AceptarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.ok;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Text = "&Guardar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.AceptarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // NotasTextBox
            // 
            this.NotasTextBox.AcceptsReturn = true;
            this.NotasTextBox.AcceptsTab = true;
            this.NotasTextBox.AutoSize = false;
            this.NotasTextBox.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.NotasTextBox.Location = new System.Drawing.Point(31, 251);
            this.NotasTextBox.MaxLength = 500;
            this.NotasTextBox.Multiline = true;
            this.NotasTextBox.Name = "NotasTextBox";
            this.NotasTextBox.Size = new System.Drawing.Size(312, 95);
            this.NotasTextBox.TabIndex = 3;
            this.NotasTextBox.TabStop = false;
            this.NotasTextBox.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.NotasTextBox_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadTextBoxItem)(this.NotasTextBox.GetChildAt(0).GetChildAt(0))).StretchVertically = true;
            ((Telerik.WinControls.UI.RadTextBoxItem)(this.NotasTextBox.GetChildAt(0).GetChildAt(0))).Font = new System.Drawing.Font("Segoe UI", 15F);
            // 
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(31, 227);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(38, 18);
            this.radLabel1.TabIndex = 6;
            this.radLabel1.Text = "Notas:";
            this.radLabel1.ThemeName = "TelerikMetroTouch";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(31, 93);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(75, 18);
            this.radLabel2.TabIndex = 7;
            this.radLabel2.Text = "Nombre Vale:";
            this.radLabel2.ThemeName = "TelerikMetroTouch";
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
            // ClienteMultiColumnComboBox
            // 
            this.ClienteMultiColumnComboBox.AutoFilter = true;
            this.ClienteMultiColumnComboBox.AutoSize = false;
            this.ClienteMultiColumnComboBox.AutoSizeDropDownHeight = true;
            this.ClienteMultiColumnComboBox.AutoSizeDropDownToBestFit = true;
            this.ClienteMultiColumnComboBox.DataSource = this.clienteBindingSource;
            this.ClienteMultiColumnComboBox.DblClickRotate = true;
            this.ClienteMultiColumnComboBox.DisplayMember = "Nombre";
            // 
            // ClienteMultiColumnComboBox.NestedRadGridView
            // 
            this.ClienteMultiColumnComboBox.EditorControl.BackColor = System.Drawing.SystemColors.Window;
            this.ClienteMultiColumnComboBox.EditorControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.ClienteMultiColumnComboBox.EditorControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ClienteMultiColumnComboBox.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ClienteMultiColumnComboBox.EditorControl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ClienteMultiColumnComboBox.EditorControl.Location = new System.Drawing.Point(0, 0);
            // 
            // 
            // 
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowAddNewRow = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowCellContextMenu = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowColumnChooser = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowColumnReorder = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowColumnResize = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowDragToGroup = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AllowRowResize = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.AutoGenerateColumns = false;
            gridViewDecimalColumn1.DataType = typeof(int);
            gridViewDecimalColumn1.EnableExpressionEditor = false;
            gridViewDecimalColumn1.FieldName = "ClienteSuministradorID";
            gridViewDecimalColumn1.HeaderText = "ClienteSuministradorID";
            gridViewDecimalColumn1.IsAutoGenerated = true;
            gridViewDecimalColumn1.IsVisible = false;
            gridViewDecimalColumn1.Name = "ClienteSuministradorID";
            gridViewTextBoxColumn1.EnableExpressionEditor = false;
            gridViewTextBoxColumn1.FieldName = "Identificacion";
            gridViewTextBoxColumn1.HeaderText = "Identificación";
            gridViewTextBoxColumn1.IsAutoGenerated = true;
            gridViewTextBoxColumn1.Name = "Identificacion";
            gridViewTextBoxColumn2.EnableExpressionEditor = false;
            gridViewTextBoxColumn2.FieldName = "Nombre";
            gridViewTextBoxColumn2.HeaderText = "Nombre";
            gridViewTextBoxColumn2.IsAutoGenerated = true;
            gridViewTextBoxColumn2.Name = "Nombre";
            gridViewDecimalColumn2.EnableExpressionEditor = false;
            gridViewDecimalColumn2.FieldName = "CantidadAcumulada";
            gridViewDecimalColumn2.HeaderText = "Acumulado";
            gridViewDecimalColumn2.IsAutoGenerated = true;
            gridViewDecimalColumn2.Name = "CantidadAcumulada";
            gridViewTextBoxColumn3.EnableExpressionEditor = false;
            gridViewTextBoxColumn3.FieldName = "Filtro";
            gridViewTextBoxColumn3.HeaderText = "Filtro";
            gridViewTextBoxColumn3.IsVisible = false;
            gridViewTextBoxColumn3.Name = "Filtro";
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewDecimalColumn1,
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewDecimalColumn2,
            gridViewTextBoxColumn3});
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.DataSource = this.clienteBindingSource;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.EnableAlternatingRowColor = true;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.EnableFiltering = true;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.EnableGrouping = false;
            filterDescriptor1.PropertyName = "Filtro";
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.FilterDescriptors.AddRange(new Telerik.WinControls.Data.FilterDescriptor[] {
            filterDescriptor1});
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.ShowFilteringRow = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.ShowRowHeaderColumn = false;
            this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.ClienteMultiColumnComboBox.EditorControl.Name = "NestedRadGridView";
            this.ClienteMultiColumnComboBox.EditorControl.ReadOnly = true;
            this.ClienteMultiColumnComboBox.EditorControl.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ClienteMultiColumnComboBox.EditorControl.ShowGroupPanel = false;
            this.ClienteMultiColumnComboBox.EditorControl.Size = new System.Drawing.Size(240, 150);
            this.ClienteMultiColumnComboBox.EditorControl.TabIndex = 0;
            this.ClienteMultiColumnComboBox.Location = new System.Drawing.Point(31, 184);
            this.ClienteMultiColumnComboBox.Name = "ClienteMultiColumnComboBox";
            this.ClienteMultiColumnComboBox.Size = new System.Drawing.Size(312, 32);
            this.ClienteMultiColumnComboBox.TabIndex = 2;
            this.ClienteMultiColumnComboBox.TabStop = false;
            this.ClienteMultiColumnComboBox.Text = "12354";
            this.ClienteMultiColumnComboBox.ThemeName = "TelerikMetroTouch";
            this.ClienteMultiColumnComboBox.ValueMember = "ClienteSuministradorId";
            this.ClienteMultiColumnComboBox.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.ClienteMultiColumnComboBox_ToolTipTextNeeded);
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.RadTextBoxElement)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Text = "12354";
            ((Telerik.WinControls.UI.RadTextBoxElement)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(2).GetChildAt(1))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.RadTextBoxElement)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("Segoe UI", 14F);
            ((Telerik.WinControls.UI.RadTextBoxItem)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(0))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.ClienteMultiColumnComboBox.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(1))).BackColor = System.Drawing.Color.White;
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataSource = typeof(CajaComun.Datos.ClienteSuministrador);
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(31, 161);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(43, 18);
            this.radLabel3.TabIndex = 9;
            this.radLabel3.Text = "Cliente:";
            this.radLabel3.ThemeName = "TelerikMetroTouch";
            // 
            // NombreTextBox
            // 
            this.NombreTextBox.EnterMoveNextControl = true;
            this.dxValidationProvider1.SetIconAlignment(this.NombreTextBox, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.NombreTextBox.Location = new System.Drawing.Point(31, 114);
            this.NombreTextBox.Name = "NombreTextBox";
            this.NombreTextBox.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.NombreTextBox.Properties.Appearance.Options.UseFont = true;
            this.NombreTextBox.Properties.MaxLength = 50;
            this.NombreTextBox.Properties.ValidateOnEnterKey = true;
            this.NombreTextBox.Size = new System.Drawing.Size(312, 34);
            this.NombreTextBox.TabIndex = 1;
            this.NombreTextBox.ToolTip = "Nombre Identificativo para el Vale";
            // 
            // dxValidationProvider1
            // 
            this.dxValidationProvider1.ValidationMode = DevExpress.XtraEditors.DXErrorProvider.ValidationMode.Auto;
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.IsRightToLeft = false;
            this.roundRectShape1.Radius = 30;
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(31, 23);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(94, 18);
            this.radLabel4.TabIndex = 10;
            this.radLabel4.Text = "Tipo Movimiento:";
            this.radLabel4.ThemeName = "TelerikMetroTouch";
            // 
            // tipoMovimientoBindingSource
            // 
            this.tipoMovimientoBindingSource.DataSource = typeof(CajaComun.Datos.TipoMovimiento);
            // 
            // TipoMovimientoDropDownList
            // 
            this.TipoMovimientoDropDownList.AutoCompleteDisplayMember = "Nombre";
            this.TipoMovimientoDropDownList.AutoCompleteValueMember = "TipoMovimientoId";
            this.TipoMovimientoDropDownList.AutoSize = false;
            this.TipoMovimientoDropDownList.DataSource = this.tipoMovimientoBindingSource;
            this.TipoMovimientoDropDownList.DisplayMember = "Nombre";
            this.TipoMovimientoDropDownList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.TipoMovimientoDropDownList.Location = new System.Drawing.Point(31, 47);
            this.TipoMovimientoDropDownList.Name = "TipoMovimientoDropDownList";
            this.TipoMovimientoDropDownList.SelectNextOnDoubleClick = true;
            this.TipoMovimientoDropDownList.Size = new System.Drawing.Size(312, 32);
            this.TipoMovimientoDropDownList.TabIndex = 0;
            this.TipoMovimientoDropDownList.ThemeName = "TelerikMetroTouch";
            this.TipoMovimientoDropDownList.ValueMember = "TipoMovimientoId";
            this.TipoMovimientoDropDownList.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.TipoMovimientoDropDownList_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).ForeColor = System.Drawing.Color.Black;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).Font = new System.Drawing.Font("Segoe UI", 14F);
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).AutoSize = true;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TipoMovimientoDropDownList.GetChildAt(0))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.StackLayoutElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2))).BackColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.RadDropDownTextBoxElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0))).Text = "";
            ((Telerik.WinControls.UI.RadDropDownTextBoxElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0))).ForeColor = System.Drawing.Color.Black;
            ((Telerik.WinControls.UI.RadDropDownTextBoxElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0))).Font = new System.Drawing.Font("Segoe UI", 14F);
            ((Telerik.WinControls.UI.RadDropDownTextBoxElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0))).Alignment = System.Drawing.ContentAlignment.TopLeft;
            ((Telerik.WinControls.UI.RadDropDownTextBoxElement)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            ((Telerik.WinControls.UI.RadTextBoxItem)(this.TipoMovimientoDropDownList.GetChildAt(0).GetChildAt(2).GetChildAt(0).GetChildAt(0).GetChildAt(0))).Alignment = System.Drawing.ContentAlignment.TopLeft;
            // 
            // DatosCliente
            // 
            this.AllowResize = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.CancelButton = this.CancelarButton;
            this.ClientSize = new System.Drawing.Size(379, 421);
            this.ControlBox = false;
            this.Controls.Add(this.TipoMovimientoDropDownList);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.NombreTextBox);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.ClienteMultiColumnComboBox);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.NotasTextBox);
            this.Controls.Add(this.CancelarButton);
            this.Controls.Add(this.AceptarButton);
            this.Name = "DatosCliente";
            this.Opacity = 0.95D;
            this.Shape = this.roundRectShape1;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.DatosCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotasTextBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NestedRadGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox.EditorControl.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox.EditorControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteMultiColumnComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NombreTextBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dxValidationProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoDropDownList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadButton AceptarButton;
        private Telerik.WinControls.UI.RadButton CancelarButton;
        private Telerik.WinControls.UI.RadTextBox NotasTextBox;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadMultiColumnComboBox ClienteMultiColumnComboBox;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private System.Windows.Forms.BindingSource clienteBindingSource;
        private DevExpress.XtraEditors.TextEdit NombreTextBox;
        private DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider dxValidationProvider1;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.MultiColumnComboGridView NestedRadGridView;
        private System.Windows.Forms.BindingSource tipoMovimientoBindingSource;
        private Telerik.WinControls.UI.RadDropDownList TipoMovimientoDropDownList;
    }
}
