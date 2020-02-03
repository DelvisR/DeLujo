namespace Caja.Interfaces
{
    partial class ExportarVentas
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
            this.EncriptaradButton = new Telerik.WinControls.UI.RadButton();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.TurnoRadDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).BeginInit();
            this.SuspendLayout();
            // 
            // EncriptaradButton
            // 
            this.EncriptaradButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncriptaradButton.Image = global::Caja.Properties.Resources.disco;
            this.EncriptaradButton.Location = new System.Drawing.Point(418, 12);
            this.EncriptaradButton.Name = "EncriptaradButton";
            this.EncriptaradButton.Size = new System.Drawing.Size(102, 34);
            this.EncriptaradButton.TabIndex = 36;
            this.EncriptaradButton.Tag = "";
            this.EncriptaradButton.Text = "&Exportar";
            this.EncriptaradButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.EncriptaradButton.Click += new System.EventHandler(this.EncriptaradButton_Click);
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Location = new System.Drawing.Point(12, 18);
            this.labelControl2.LookAndFeel.SkinName = "High Contrast";
            this.labelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(49, 21);
            this.labelControl2.TabIndex = 39;
            this.labelControl2.Text = "Turno:";
            // 
            // TurnoRadDropDownList
            // 
            this.TurnoRadDropDownList.DropDownMinSize = new System.Drawing.Size(250, 0);
            this.TurnoRadDropDownList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.TurnoRadDropDownList.Location = new System.Drawing.Point(67, 16);
            this.TurnoRadDropDownList.Name = "TurnoRadDropDownList";
            this.TurnoRadDropDownList.Size = new System.Drawing.Size(316, 20);
            this.TurnoRadDropDownList.TabIndex = 40;
            this.TurnoRadDropDownList.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            // 
            // ExportarVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 63);
            this.Controls.Add(this.TurnoRadDropDownList);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.EncriptaradButton);
            this.Name = "ExportarVentas";
            this.Text = "Exportar Ventas";
            this.Load += new System.EventHandler(this.ExportarVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadButton EncriptaradButton;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private Telerik.WinControls.UI.RadDropDownList TurnoRadDropDownList;

    }
}