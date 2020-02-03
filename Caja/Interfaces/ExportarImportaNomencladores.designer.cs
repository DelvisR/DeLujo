namespace Caja.Interfaces
{
    partial class ExportarImportaNomencladores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExportarImportaNomencladores));
            this.SeleccionRadDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EncriptaradButton = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.SeleccionRadDropDownList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).BeginInit();
            this.SuspendLayout();
            // 
            // SeleccionRadDropDownList
            // 
            this.SeleccionRadDropDownList.DropDownMinSize = new System.Drawing.Size(250, 0);
            this.SeleccionRadDropDownList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.SeleccionRadDropDownList.Location = new System.Drawing.Point(12, 39);
            this.SeleccionRadDropDownList.Name = "SeleccionRadDropDownList";
            this.SeleccionRadDropDownList.Size = new System.Drawing.Size(316, 20);
            this.SeleccionRadDropDownList.TabIndex = 41;
            this.SeleccionRadDropDownList.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.SeleccionRadDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.SeleccionRadDropDownList.GetChildAt(0))).AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Location = new System.Drawing.Point(45, 12);
            this.labelControl2.LookAndFeel.SkinName = "High Contrast";
            this.labelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(246, 21);
            this.labelControl2.TabIndex = 42;
            this.labelControl2.Text = "Seleccionar elemento a Exportar:";
            // 
            // EncriptaradButton
            // 
            this.EncriptaradButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncriptaradButton.Image = ((System.Drawing.Image)(resources.GetObject("EncriptaradButton.Image")));
            this.EncriptaradButton.Location = new System.Drawing.Point(116, 75);
            this.EncriptaradButton.Name = "EncriptaradButton";
            this.EncriptaradButton.Size = new System.Drawing.Size(102, 34);
            this.EncriptaradButton.TabIndex = 43;
            this.EncriptaradButton.Tag = "";
            this.EncriptaradButton.Text = "&Exportar";
            this.EncriptaradButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.EncriptaradButton.Click += new System.EventHandler(this.EncriptaradButton_Click);
            // 
            // ExportarImportaNomencladores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(346, 121);
            this.Controls.Add(this.EncriptaradButton);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.SeleccionRadDropDownList);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ExportarImportaNomencladores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exportar Seleccionados";
            this.Load += new System.EventHandler(this.ExportarImportaNomencladores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SeleccionRadDropDownList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadDropDownList SeleccionRadDropDownList;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private Telerik.WinControls.UI.RadButton EncriptaradButton;


    }
}