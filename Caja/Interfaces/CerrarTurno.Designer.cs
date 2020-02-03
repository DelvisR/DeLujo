namespace Caja.Interfaces
{
    partial class CerrarTurno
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
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.roundRectShape1 = new Telerik.WinControls.RoundRectShape(this.components);
            this.radTitleBar1 = new Telerik.WinControls.UI.RadTitleBar();
            this.CancelarButton = new Telerik.WinControls.UI.RadButton();
            this.AceptarButton = new Telerik.WinControls.UI.RadButton();
            this.CerrarTurnoDateEdit = new DevExpress.XtraEditors.DateEdit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoDateEdit.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // radLabel7
            // 
            this.radLabel7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel7.ForeColor = System.Drawing.Color.MintCream;
            this.radLabel7.Location = new System.Drawing.Point(23, 57);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(113, 25);
            this.radLabel7.TabIndex = 20;
            this.radLabel7.Text = "Fecha y Hora:";
            // 
            // roundRectShape1
            // 
            this.roundRectShape1.Radius = 10;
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
            this.radTitleBar1.Size = new System.Drawing.Size(368, 35);
            this.radTitleBar1.TabIndex = 26;
            this.radTitleBar1.TabStop = false;
            this.radTitleBar1.Text = "Cerrar Turno";
            this.radTitleBar1.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.radTitleBar1.GetChildAt(0))).Text = "Cerrar Turno";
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
            // CancelarButton
            // 
            this.CancelarButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelarButton.Image = global::Caja.Properties.Resources.cancelar;
            this.CancelarButton.Location = new System.Drawing.Point(234, 123);
            this.CancelarButton.Name = "CancelarButton";
            // 
            // 
            // 
            this.CancelarButton.RootElement.ApplyShapeToControl = true;
            this.CancelarButton.Size = new System.Drawing.Size(110, 40);
            this.CancelarButton.TabIndex = 4;
            this.CancelarButton.Text = "Cance&lar";
            this.CancelarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelarButton.ThemeName = "TelerikMetro";
            this.CancelarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.cancelar;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.CancelarButton.GetChildAt(0))).Text = "Cance&lar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.CancelarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // AceptarButton
            // 
            this.AceptarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarButton.Image = global::Caja.Properties.Resources.ok;
            this.AceptarButton.Location = new System.Drawing.Point(28, 123);
            this.AceptarButton.Name = "AceptarButton";
            // 
            // 
            // 
            this.AceptarButton.RootElement.ApplyShapeToControl = true;
            this.AceptarButton.Size = new System.Drawing.Size(108, 40);
            this.AceptarButton.TabIndex = 3;
            this.AceptarButton.Text = "&Cerrar";
            this.AceptarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AceptarButton.ThemeName = "TelerikMetro";
            this.AceptarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.AceptarButton.Click += new System.EventHandler(this.AceptarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.ok;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.AceptarButton.GetChildAt(0))).Text = "&Cerrar";
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.AceptarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // CerrarTurnoDateEdit
            // 
            this.CerrarTurnoDateEdit.EditValue = null;
            this.CerrarTurnoDateEdit.Location = new System.Drawing.Point(136, 58);
            this.CerrarTurnoDateEdit.Name = "CerrarTurnoDateEdit";
            this.CerrarTurnoDateEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.CerrarTurnoDateEdit.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.Appearance.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.Appearance.Options.UseTextOptions = true;
            this.CerrarTurnoDateEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CerrarTurnoDateEdit.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceDisabled.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDown.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHeader.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHeader.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHeaderHighlight.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHeaderHighlight.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHighlight.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceDropDownHighlight.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceFocused.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceFocused.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceReadOnly.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceReadOnly.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.AppearanceWeekNumber.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.AppearanceWeekNumber.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CerrarTurnoDateEdit.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Appearance.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceDisabled.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceDisabled.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceFocused.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceFocused.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceReadOnly.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.AppearanceReadOnly.Options.UseFont = true;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Mask.BeepOnError = true;
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Mask.EditMask = "h:mm t";
            this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties.Mask.UseMaskAsDisplayFormat = true;
            this.CerrarTurnoDateEdit.Properties.Mask.BeepOnError = true;
            this.CerrarTurnoDateEdit.Properties.Mask.EditMask = "dd/MM/yyyy h:mm t";
            this.CerrarTurnoDateEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.CerrarTurnoDateEdit.Properties.ValidateOnEnterKey = true;
            this.CerrarTurnoDateEdit.Size = new System.Drawing.Size(202, 28);
            this.CerrarTurnoDateEdit.TabIndex = 0;
            this.CerrarTurnoDateEdit.ToolTip = "Fecha de Cierre del Turno";
            // 
            // CerrarTurno
            // 
            this.AcceptButton = this.AceptarButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.CancelarButton;
            this.ClientSize = new System.Drawing.Size(368, 198);
            this.Controls.Add(this.CerrarTurnoDateEdit);
            this.Controls.Add(this.radTitleBar1);
            this.Controls.Add(this.CancelarButton);
            this.Controls.Add(this.AceptarButton);
            this.Controls.Add(this.radLabel7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CerrarTurno";
            this.Shape = this.roundRectShape1;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cerrar Turno";
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radTitleBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CancelarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AceptarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoDateEdit.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoDateEdit.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.RoundRectShape roundRectShape1;
        private Telerik.WinControls.UI.RadButton CancelarButton;
        private Telerik.WinControls.UI.RadButton AceptarButton;
        private Telerik.WinControls.UI.RadTitleBar radTitleBar1;
        private DevExpress.XtraEditors.DateEdit CerrarTurnoDateEdit;
    }
}
