using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraPivotGrid;

namespace CajaComunWin.Controles
{
    [UserRepositoryItem("RegisterLayoutMRUEdit")]
    public class RepositoryItemLayoutMRUEdit : RepositoryItemMRUEdit
    {
        static RepositoryItemLayoutMRUEdit()
        {
            RegisterLayoutMRUEdit();
        }

        public const string CustomEditName = "LayoutMRUEdit";

        public RepositoryItemLayoutMRUEdit()
        {
        }

        public override string EditorTypeName
        {
            get
            {
                return CustomEditName;
            }
        }

        public static void RegisterLayoutMRUEdit()
        {
            Image img = null;
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(CustomEditName, typeof(LayoutMRUEdit), typeof(RepositoryItemLayoutMRUEdit), typeof(LayoutMRUEditViewInfo), new LayoutMRUEditPainter(), true, img));
        }

        /*========================Ya hay un evento en la versión 15===========================================*/
        static readonly object fMRUItemDeleting = new object();
        public event EventHandler<MRUItemDeletingEventArgs> MRUItemDeleting
        {
            add { Events.AddHandler(fMRUItemDeleting, value); }
            remove { Events.RemoveHandler(fMRUItemDeleting, value); }
        }

        internal void RaiseMRUItemDeleting(MRUItemDeletingEventArgs args)
        {
            EventHandler<MRUItemDeletingEventArgs> handler = Events[fMRUItemDeleting] as EventHandler<MRUItemDeletingEventArgs>;
            if (handler != null)
                handler(this, args);
        }

        /*===================================================================*/

        public override void Assign(RepositoryItem item)
        {
            BeginUpdate();
            try
            {
                base.Assign(item);

                var source = item as RepositoryItemLayoutMRUEdit;
                if (source == null) return;
                /*=================================================================*/
                Events.AddHandler(fMRUItemDeleting, source.Events[fMRUItemDeleting]);
                /*=================================================================*/
            }
            finally
            {
                EndUpdate();
            }
        }
    }

    [ToolboxItem(true)]
    public class LayoutMRUEdit : MRUEdit
    {
        private static CajaDataContext _dContext;
        private static PivotGridControl _pivotControl;
        private Stream _originalLayout = new MemoryStream();

        private readonly PivotGridOptionsLayout _pivotGridOptionsLayout = null;//new PivotGridOptionsLayout { StoreVisualOptions = true, StoreDataSettings = true};

        public CajaDataContext DContext
        {
            get { return _dContext; }
            set
            {
                if (value == null) return;

                if (_pivotControl == null) throw new Exception("Debe definir primero el Nombre del Control asociado (ControlName) al LayoutMRUEdit");
                
                _dContext = value;

                Properties.AddingMRUItem -= PropertiesOnAddingMruItem;

                var layouts = _dContext.sys_Layout.Where(s => s.Control == Encoding.UTF8.GetBytes(_pivotControl.Name)).OrderBy(s=>s.Name)
                    .Select(s => s.Name).ToList().Select(s => Encoding.UTF8.GetString(s)).ToList();
                
                if (layouts.Any())
                {
                    Properties.Items.AddRange(layouts);
                    EditValue = layouts[0];
                }

                Properties.AddingMRUItem += PropertiesOnAddingMruItem;
            }
        }

        /// <summary>
        /// Nombre del control asociado al Layout
        /// </summary>
        public PivotGridControl PivotControl
        {
            get { return _pivotControl; }
            set
            {
                if (value == null) return;

                _pivotControl = value;

                //Salvo el diseño original en una variable
                _pivotControl.SaveLayoutToStream(_originalLayout, _pivotGridOptionsLayout);
            }
        }

        static LayoutMRUEdit()
        {
            RepositoryItemLayoutMRUEdit.RegisterLayoutMRUEdit();
        }

        public LayoutMRUEdit()
        {
            Properties.AllowMouseWheel = false;
            Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            Properties.Appearance.Font = new System.Drawing.Font("Arial", 11F);
            Properties.Appearance.Options.UseFont = true;
            Properties.AppearanceDropDown.Font = new System.Drawing.Font("Arial", 11F);
            Properties.AppearanceDropDown.Options.UseFont = true;

            var serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            var serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            var serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();

            Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", 20, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Redo, "reset", 18, true, true, true, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)), serializableAppearanceObject2, "Restablecer diseño original (Ctrl+R)", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.OK, "save", 18, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)), serializableAppearanceObject3, "Guardar personalización (Ctrl+G)", null, null, true)});
            Properties.CycleOnDblClick = false;
            Properties.LookAndFeel.SkinName = "Office 2010 Blue";
            Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            Properties.MaxLength = 50;
            Properties.Sorted = true;
            ToolTip = "Personalizaciones al diseño";

            Properties.MRUItemDeleting += PropertiesOnRemovingMruItem;

            Properties.Items.CollectionChanged += ItemsOnCollectionChanged;

            SelectedIndexChanged += OnSelectedIndexChanged;

            Properties.ButtonClick += PropertiesOnButtonClick;
        }



        private void PropertiesOnButtonClick(object sender, ButtonPressedEventArgs e)
        {
            switch (e.Button.Caption)
            {
                case "save":
                    if (XtraMessageBox.Show(Globales.MsBoxLook(), "¿Salvar personalización del diseño?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        SaveLayoutDB(Text);
                    break;
                case "reset":
                    Text = "";
                    LoadLayout(_originalLayout);
                    break;
            }
        }

        sys_Layout GetSysLayout(string name)
        {
            return  _dContext.sys_Layout.FirstOrDefault(l => l.Control == Encoding.UTF8.GetBytes(_pivotControl.Name) && l.Name == Encoding.UTF8.GetBytes(name)) ; 
        }

        private void LoadLayoutDB(string name)
        {
            var layoutDB = GetSysLayout(name);

            if (layoutDB != null)
                LoadLayout(new MemoryStream(layoutDB.Layout));
        }

        private void LoadLayout(Stream mStream)
        {
            mStream.Seek(0, SeekOrigin.Begin);
            _pivotControl.RestoreLayoutFromStream(mStream, _pivotGridOptionsLayout);
        }

        private void SaveLayoutDB(string name)
        {
            var layout = new MemoryStream();
            _pivotControl.SaveLayoutToStream(layout, _pivotGridOptionsLayout);

            //busco si existe
            var layoutDB = _dContext.sys_Layout.FirstOrDefault(l => l.Control == Encoding.UTF8.GetBytes(_pivotControl.Name) && l.Name == Encoding.UTF8.GetBytes(name));
            if (layoutDB == null)
            {
                layoutDB = new sys_Layout { Control = Encoding.UTF8.GetBytes(_pivotControl.Name), Name = Encoding.UTF8.GetBytes(name) };
                _dContext.sys_Layout.InsertOnSubmit(layoutDB);
            }
            layoutDB.Layout = layout.GetBuffer();
            //layoutDB.Layout = Encoding.UTF8.GetString(layout.GetBuffer(), 0, Convert.ToInt32(layout.Position));
            _dContext.SubmitChanges(TipoSubmit.Directo);
        }

        private void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectedIndex == -1) return;

            if (_pivotControl == null || _dContext == null)
                throw new Exception("Debe definir Nombre del Control asociado al LayoutMRUEdit (PivotControl) y asognarle el DataContext (DContext)");

            LoadLayoutDB(SelectedItem.ToString());
        }

        private void PropertiesOnRemovingMruItem(object sender, MRUItemDeletingEventArgs e)
        {
            e.Cancel = XtraMessageBox.Show(Globales.MsBoxLook(),"¿Eliminar personalización del diseño?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.No;
        }

        private void PropertiesOnAddingMruItem(object sender, AddingMRUItemEventArgs e)
        {
            e.Cancel = XtraMessageBox.Show(Globales.MsBoxLook(),"¿Agregar personalización del diseño?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.No;
        }

        private void ItemsOnCollectionChanged(object sender, CollectionChangeEventArgs e)
        {
            if (e.Action != CollectionChangeAction.Refresh && (_pivotControl == null || _dContext == null))
                throw new Exception("Debe definir Nombre del Control asociado al LayoutMRUEdit (ControlName) y asognarle el DataContext (DContext)");

            switch (e.Action)
            {
                case CollectionChangeAction.Add:
                    SaveLayoutDB(e.Element.ToString());
                    break;
                case CollectionChangeAction.Remove:
                    var item = GetSysLayout(e.Element.ToString());
                    if (item != null)
                    {
                        _dContext.sys_Layout.DeleteOnSubmit(item);
                        _dContext.SubmitChanges(TipoSubmit.Directo);
                    }
                    break;
            }
            
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemLayoutMRUEdit Properties
        {
            get
            {
                return base.Properties as RepositoryItemLayoutMRUEdit;
            }
        }

        /**************************************************/
        protected override void OnActionItemClick(ListItemActionInfo action)
        {
            var result = new MRUItemDeletingEventArgs(action.Item);

            Properties.RaiseMRUItemDeleting(result);

            if (result.Cancel) return;

            base.OnActionItemClick(action);
        }
        /***************************************************/

        public override string EditorTypeName
        {
            get
            {
                return RepositoryItemLayoutMRUEdit.CustomEditName;
            }
        }

        protected override PopupBaseForm CreatePopupForm()
        {
            return new LayoutMRUEditPopupForm(this);
        }
    }

    public class LayoutMRUEditViewInfo : MRUEditViewInfo
    {
        public LayoutMRUEditViewInfo(RepositoryItem item)
            : base(item)
        {
        }
    }

    public class LayoutMRUEditPainter : ButtonEditPainter
    {
        public LayoutMRUEditPainter()
        {
        }
    }

    public class LayoutMRUEditPopupForm : PopupMRUForm
    {
        public LayoutMRUEditPopupForm(LayoutMRUEdit ownerEdit)
            : base(ownerEdit)
        {
        }
    }

    /*==============================================================*/
    public class MRUItemDeletingEventArgs : EventArgs
    {
        public MRUItemDeletingEventArgs(object item)
        {
            fItem = item;
            Cancel = false;
        }

        object fItem;

        public object Item
        {
            get { return fItem; }
        }

        public bool Cancel { get; set; }
    }
    /*===================================================*/
}
