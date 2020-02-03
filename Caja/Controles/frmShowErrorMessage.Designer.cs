using System.Windows.Forms;

namespace Caja.Controles
{
    partial class frmShowErrorMessage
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
            this.lblMessageText = new System.Windows.Forms.Label();
            this.pnlShowMessage = new System.Windows.Forms.Panel();
            this.Detallesbutton = new System.Windows.Forms.Button();
            this.Abortarbutton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.DetallestextBox = new System.Windows.Forms.TextBox();
            this.pnlShowMessage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMessageText
            // 
            this.lblMessageText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMessageText.BackColor = System.Drawing.Color.Transparent;
            this.lblMessageText.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessageText.Location = new System.Drawing.Point(63, 9);
            this.lblMessageText.Name = "lblMessageText";
            this.lblMessageText.Size = new System.Drawing.Size(430, 50);
            this.lblMessageText.TabIndex = 0;
            // 
            // pnlShowMessage
            // 
            this.pnlShowMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlShowMessage.AutoSize = true;
            this.pnlShowMessage.BackColor = System.Drawing.Color.Transparent;
            this.pnlShowMessage.Controls.Add(this.Detallesbutton);
            this.pnlShowMessage.Controls.Add(this.Abortarbutton);
            this.pnlShowMessage.Location = new System.Drawing.Point(6, 70);
            this.pnlShowMessage.Name = "pnlShowMessage";
            this.pnlShowMessage.Size = new System.Drawing.Size(491, 31);
            this.pnlShowMessage.TabIndex = 1;
            // 
            // Detallesbutton
            // 
            this.Detallesbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Detallesbutton.AutoSize = true;
            this.Detallesbutton.FlatAppearance.BorderSize = 0;
            this.Detallesbutton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Detallesbutton.Location = new System.Drawing.Point(7, 3);
            this.Detallesbutton.MinimumSize = new System.Drawing.Size(0, 24);
            this.Detallesbutton.Name = "Detallesbutton";
            this.Detallesbutton.Size = new System.Drawing.Size(93, 24);
            this.Detallesbutton.TabIndex = 0;
            this.Detallesbutton.Text = "Ver &Detalles >>";
            this.Detallesbutton.UseVisualStyleBackColor = true;
            this.Detallesbutton.Click += new System.EventHandler(this.Detallesbutton_Click);
            // 
            // Abortarbutton
            // 
            this.Abortarbutton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Abortarbutton.AutoSize = true;
            this.Abortarbutton.DialogResult = System.Windows.Forms.DialogResult.Abort;
            this.Abortarbutton.FlatAppearance.BorderSize = 0;
            this.Abortarbutton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Abortarbutton.Location = new System.Drawing.Point(412, 3);
            this.Abortarbutton.MinimumSize = new System.Drawing.Size(0, 24);
            this.Abortarbutton.Name = "Abortarbutton";
            this.Abortarbutton.Size = new System.Drawing.Size(75, 24);
            this.Abortarbutton.TabIndex = 2;
            this.Abortarbutton.Text = "&Cerrar";
            this.Abortarbutton.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::Caja.Properties.Resources.error;
            this.pictureBox1.Location = new System.Drawing.Point(13, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // DetallestextBox
            // 
            this.DetallestextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DetallestextBox.BackColor = System.Drawing.Color.White;
            this.DetallestextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DetallestextBox.Location = new System.Drawing.Point(13, 107);
            this.DetallestextBox.Multiline = true;
            this.DetallestextBox.Name = "DetallestextBox";
            this.DetallestextBox.ReadOnly = true;
            this.DetallestextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DetallestextBox.Size = new System.Drawing.Size(480, 190);
            this.DetallestextBox.TabIndex = 3;
            this.DetallestextBox.Visible = false;
            // 
            // frmShowErrorMessage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(509, 107);
            this.Controls.Add(this.DetallestextBox);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlShowMessage);
            this.Controls.Add(this.lblMessageText);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmShowErrorMessage";
            this.Opacity = 0.98D;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Shown += new System.EventHandler(this.frmShowMessage_Shown);
            this.pnlShowMessage.ResumeLayout(false);
            this.pnlShowMessage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMessageText;
        private System.Windows.Forms.Panel pnlShowMessage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button Abortarbutton;
        private Button Detallesbutton;
        private TextBox DetallestextBox;
    }
}