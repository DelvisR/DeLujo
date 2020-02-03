namespace Caja.Interfaces
{
    partial class ImportarNomencladores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportarNomencladores));
            this.ExaminarButton = new DevExpress.XtraEditors.SimpleButton();
            this.FicherotextBox = new System.Windows.Forms.TextBox();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.SeleccionRadDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            this.EncriptaradButton = new Telerik.WinControls.UI.RadButton();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.SeleccionRadDropDownList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ExaminarButton
            // 
            this.ExaminarButton.Image = global::Caja.Properties.Resources.Open_24x24;
            this.ExaminarButton.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.ExaminarButton.Location = new System.Drawing.Point(629, 37);
            this.ExaminarButton.LookAndFeel.SkinName = "Summer 2008";
            this.ExaminarButton.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ExaminarButton.Name = "ExaminarButton";
            this.ExaminarButton.Size = new System.Drawing.Size(54, 34);
            this.ExaminarButton.TabIndex = 35;
            this.ExaminarButton.ToolTip = "Buscar fichero en disco";
            this.ExaminarButton.Click += new System.EventHandler(this.ExaminarButton_Click);
            // 
            // FicherotextBox
            // 
            this.FicherotextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FicherotextBox.Location = new System.Drawing.Point(290, 45);
            this.FicherotextBox.Name = "FicherotextBox";
            this.FicherotextBox.Size = new System.Drawing.Size(316, 26);
            this.FicherotextBox.TabIndex = 34;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Location = new System.Drawing.Point(28, 50);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(186, 21);
            this.labelControl1.TabIndex = 36;
            this.labelControl1.Text = "Fichero de Actualización:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Location = new System.Drawing.Point(28, 12);
            this.labelControl2.LookAndFeel.SkinName = "High Contrast";
            this.labelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(246, 21);
            this.labelControl2.TabIndex = 44;
            this.labelControl2.Text = "Seleccionar elemento a Exportar:";
            // 
            // SeleccionRadDropDownList
            // 
            this.SeleccionRadDropDownList.DropDownMinSize = new System.Drawing.Size(250, 0);
            this.SeleccionRadDropDownList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.SeleccionRadDropDownList.Location = new System.Drawing.Point(290, 13);
            this.SeleccionRadDropDownList.Name = "SeleccionRadDropDownList";
            this.SeleccionRadDropDownList.Size = new System.Drawing.Size(316, 20);
            this.SeleccionRadDropDownList.TabIndex = 43;
            this.SeleccionRadDropDownList.ThemeName = "TelerikMetroTouch";
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.SeleccionRadDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.SeleccionRadDropDownList.GetChildAt(0))).AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            // 
            // EncriptaradButton
            // 
            this.EncriptaradButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncriptaradButton.Image = ((System.Drawing.Image)(resources.GetObject("EncriptaradButton.Image")));
            this.EncriptaradButton.Location = new System.Drawing.Point(301, 93);
            this.EncriptaradButton.Name = "EncriptaradButton";
            this.EncriptaradButton.Size = new System.Drawing.Size(102, 34);
            this.EncriptaradButton.TabIndex = 45;
            this.EncriptaradButton.Tag = "";
            this.EncriptaradButton.Text = "&Importar";
            this.EncriptaradButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.EncriptaradButton.Click += new System.EventHandler(this.EncriptaradButton_Click);
            // 
            // ImportarNomencladores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 149);
            this.Controls.Add(this.EncriptaradButton);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.SeleccionRadDropDownList);
            this.Controls.Add(this.ExaminarButton);
            this.Controls.Add(this.FicherotextBox);
            this.Controls.Add(this.labelControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ImportarNomencladores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Importar Seleccionados";
            this.Load += new System.EventHandler(this.ImportarNomencladores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SeleccionRadDropDownList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton ExaminarButton;
        private System.Windows.Forms.TextBox FicherotextBox;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private Telerik.WinControls.UI.RadDropDownList SeleccionRadDropDownList;
        private Telerik.WinControls.UI.RadButton EncriptaradButton;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
    }
}