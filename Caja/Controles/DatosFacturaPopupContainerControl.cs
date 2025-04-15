using Caja.Interfaces;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Globalization;

namespace Caja.Controles
{
    [ToolboxItem(true)]
    public class DatosFacturaPopupContainerControl : PopupContainerControl
    {
        private LabelControl _clienteFacturaLabel;
        private LabelControl _telefonoFacturaLabel;
        private LabelControl _identificacionFacturaLabel;
        private LabelControl _direccionFacturaLabel;

        public TextEdit Cliente { get; set; }
        public TextEdit Telefono { get; set; }
        public TextEdit Identificacion { get; set; }
        public MemoEdit Direccion { get; set; }

        private SimpleButton _aceptarDetFactBtn;

        public event EventHandler ClicBotonAceptar;

        public DatosFacturaPopupContainerControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var resources = new ComponentResourceManager(typeof(Movimientos));

            _aceptarDetFactBtn = new SimpleButton();
            _direccionFacturaLabel = new LabelControl();
            Direccion = new MemoEdit();
            _telefonoFacturaLabel = new LabelControl();
            Telefono = new TextEdit();
            _identificacionFacturaLabel = new LabelControl();
            Identificacion = new TextEdit();
            _clienteFacturaLabel = new LabelControl();
            Cliente = new TextEdit();

            Controls.Add(_aceptarDetFactBtn);
            Controls.Add(_direccionFacturaLabel);
            Controls.Add(Direccion);
            Controls.Add(_telefonoFacturaLabel);
            Controls.Add(Telefono);
            Controls.Add(_identificacionFacturaLabel);
            Controls.Add(Identificacion);
            Controls.Add(_clienteFacturaLabel);
            Controls.Add(Cliente);
            Name = "detalleFacturaPopupContainer";
            Size = new System.Drawing.Size(382, 312);

            // 
            // AceptarDetFactBtn
            // 
            _aceptarDetFactBtn.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _aceptarDetFactBtn.Appearance.Options.UseFont = true;
            _aceptarDetFactBtn.ImageOptions.Image = global::Caja.Properties.Resources.Check_16;
            _aceptarDetFactBtn.Location = new System.Drawing.Point(133, 271);
            _aceptarDetFactBtn.Name = "AceptarDetFactBtn";
            _aceptarDetFactBtn.Size = new System.Drawing.Size(118, 33);
            _aceptarDetFactBtn.TabIndex = 5;
            _aceptarDetFactBtn.Text = "Aceptar";
            _aceptarDetFactBtn.Click += OnClicBotonAceptar;

            // 
            // direccionFacturaLabel OK
            // 
            _direccionFacturaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _direccionFacturaLabel.Appearance.Options.UseFont = true;
            _direccionFacturaLabel.Location = new System.Drawing.Point(11, 173);
            _direccionFacturaLabel.Name = "direccionFacturaLabel";
            _direccionFacturaLabel.Size = new System.Drawing.Size(102, 24);
            _direccionFacturaLabel.TabIndex = 7;
            _direccionFacturaLabel.Text = "Dirección:";

            // 
            // direccionFactura OK
            // 
            Direccion.EditValue = "";
            Direccion.EnterMoveNextControl = true;
            Direccion.Location = new System.Drawing.Point(11, 203);
            Direccion.Name = "direccionFactura";
            Direccion.Properties.AcceptsReturn = false;
            Direccion.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.5F);
            Direccion.Properties.Appearance.Options.UseFont = true;
            Direccion.Properties.MaxLength = 500;
            Direccion.Properties.ScrollBars = System.Windows.Forms.ScrollBars.None;
            Direccion.Size = new System.Drawing.Size(360, 55);
            Direccion.TabIndex = 5;

            // 
            // telefonoFacturaLabel OK
            // 
            _telefonoFacturaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _telefonoFacturaLabel.Appearance.Options.UseFont = true;
            _telefonoFacturaLabel.Location = new System.Drawing.Point(204, 88);
            _telefonoFacturaLabel.Name = "telefonoFacturaLabel";
            _telefonoFacturaLabel.Size = new System.Drawing.Size(94, 24);
            _telefonoFacturaLabel.TabIndex = 5;
            _telefonoFacturaLabel.Text = "Teléfono:";

            // 
            // telefonoFactura OK
            // 
            Telefono.EditValue = "";
            Telefono.EnterMoveNextControl = true;
            Telefono.Location = new System.Drawing.Point(204, 118);
            Telefono.Name = "telefonoFactura";
            Telefono.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            Telefono.Properties.Appearance.Options.UseFont = true;
            Telefono.Properties.BeepOnError = true;
            Telefono.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            Telefono.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            Telefono.Properties.MaskSettings.Set("mask", "$|[0-9 ,]{8,20}");
            Telefono.Properties.MaskSettings.Set("allowBlankInput", true);
            Telefono.Properties.MaskSettings.Set("isAutoComplete", false);
            Telefono.Properties.MaskSettings.Set("showPlaceholders", false);
            Telefono.Properties.MaxLength = 20;
            Telefono.Properties.ValidateOnEnterKey = true;
            Telefono.Size = new System.Drawing.Size(165, 30);
            Telefono.TabIndex = 4;
            Telefono.Tag = "";

            // 
            // identificacionFacturaLabel OK
            // 
            _identificacionFacturaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _identificacionFacturaLabel.Appearance.Options.UseFont = true;
            _identificacionFacturaLabel.Location = new System.Drawing.Point(11, 88);
            _identificacionFacturaLabel.Name = "identificacionFacturaLabel";
            _identificacionFacturaLabel.Size = new System.Drawing.Size(107, 24);
            _identificacionFacturaLabel.TabIndex = 3;
            _identificacionFacturaLabel.Text = "Identidad:";

            // 
            // identificacionFactura OK
            // 
            Identificacion.EditValue = "";
            Identificacion.EnterMoveNextControl = true;
            Identificacion.Location = new System.Drawing.Point(11, 118);
            Identificacion.Name = "identificacionFactura";
            Identificacion.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            Identificacion.Properties.Appearance.Options.UseFont = true;
            Identificacion.Properties.BeepOnError = true;
            Identificacion.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            Identificacion.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            Identificacion.Properties.MaskSettings.Set("mask", @"$|(\d{2})(01(0[1-9]|[12]\d|3[01])|02(0[1-9]|1\d|2[0-9])|03(0[1-9]|[12]\d|3[01])|04(0[1-9]|[12]\d|30)|05(0[1-9]|[12]\d|3[01])|06(0[1-9]|[12]\d|30)|07(0[1-9]|[12]\d|3[01])|08(0[1-9]|[12]\d|3[01])|09(0[1-9]|[12]\d|30)|10(0[1-9]|[12]\d|3[01])|11(0[1-9]|[12]\d|30)|12(0[1-9]|[12]\d|3[01]))(\d{5})");
            Identificacion.Properties.MaskSettings.Set("allowBlankInput", true);
            Identificacion.Properties.MaskSettings.Set("isAutoComplete", false);
            Identificacion.Properties.MaskSettings.Set("showPlaceholders", false);
            Identificacion.Properties.MaxLength = 11;
            Identificacion.Properties.ValidateOnEnterKey = true;
            Identificacion.Size = new System.Drawing.Size(165, 30);
            Identificacion.TabIndex = 2;

            // 
            // clienteFacturaLabel OK
            // 
            _clienteFacturaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _clienteFacturaLabel.Appearance.Options.UseFont = true;
            _clienteFacturaLabel.Location = new System.Drawing.Point(11, 9);
            _clienteFacturaLabel.Name = "clienteFacturaLabel";
            _clienteFacturaLabel.Size = new System.Drawing.Size(87, 24);
            _clienteFacturaLabel.TabIndex = 1;
            _clienteFacturaLabel.Text = "Nombre:";

            // 
            // clienteFactura OK
            // 
            Cliente.EditValue = "";
            Cliente.EnterMoveNextControl = true;
            Cliente.Location = new System.Drawing.Point(11, 39);
            Cliente.Name = "clienteFactura";
            Cliente.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            Cliente.Properties.Appearance.Options.UseFont = true;
            Cliente.Properties.BeepOnError = true;
            Cliente.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            Cliente.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            Cliente.Properties.MaskSettings.Set("mask", "[A-Za-zÁÉÍÓÚáéíóúÑñÜü\' .]{1,100}");
            Cliente.Properties.MaskSettings.Set("allowBlankInput", false);
            Cliente.Properties.MaskSettings.Set("isAutoComplete", false);
            Cliente.Properties.MaskSettings.Set("showPlaceholders", false);
            Cliente.Properties.MaxLength = 100;
            Cliente.Properties.ValidateOnEnterKey = true;
            Cliente.Size = new System.Drawing.Size(360, 30);
            Cliente.TabIndex = 0;
            Cliente.EditValueChanged += clienteFactura_EditValueChanged;
        }

        private void clienteFactura_EditValueChanged(object sender, EventArgs e)
        {
            if (!(sender is TextEdit textEdit) || textEdit.EditValue == null) return;

            var value = textEdit.EditValue.ToString();
            if (value == value.ToUpper()) return;
            var ti = CultureInfo.GetCultureInfo("es-ES").TextInfo;
            textEdit.EditValue = ti.ToTitleCase(value.ToLower());
        }

        protected virtual void OnClicBotonAceptar(object sender, EventArgs e)
        {
            Cliente.IsModified = true;
            ClicBotonAceptar?.Invoke(this, EventArgs.Empty);
        }
    }
}
