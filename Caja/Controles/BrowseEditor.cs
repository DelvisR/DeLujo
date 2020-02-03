using System;
using Telerik.WinControls.UI;
using Telerik.WinControls;
using System.Windows.Forms;

namespace Telerik.Examples.WinControls.GridView.CustomEditors
{
    public class BrowseEditor : BaseGridEditor
    {
        string filter;
        bool endEditOnLostFocus = true;

        public override object Value
        {
            get
            {
                var editor = (BrowseEditorElement)EditorElement;
                return editor.TextBox.Text;
            }
            set
            {
                var editor = (BrowseEditorElement)EditorElement;
                if (value != null && value != DBNull.Value)
                {
                    editor.TextBox.Text = value.ToString();
                }
                else
                {
                    editor.TextBox.Text = "";
                }
            }
        }

        public override bool EndEditOnLostFocus
        {
            get { return endEditOnLostFocus; }
        }

        public string Filter
        {
            get { return filter; }
            set { filter = value; }
        }

        public override void Initialize(object owner, object value)
        {
            base.Initialize(owner, value);

            Filter = "Ficheros JPEG|*.jpg|Ficheros PNG|*.png|Todos los Fichero|*.*";
        }

        public override void BeginEdit()
        {
            base.BeginEdit();
            var editor = (BrowseEditorElement)EditorElement;
            editor.TextBox.SelectAll();
            editor.TextBox.HostedControl.Focus();
            editor.TextBox.TextChanging += TextBox_TextChanging;
            editor.TextBox.TextChanged += TextBox_TextChanged;
            editor.TextBox.KeyDown += TextBox_KeyDown;
            editor.Button.Click += Button_Click;
            
        }

        public override bool EndEdit()
        {
            var editor = (BrowseEditorElement)this.EditorElement;
            editor.TextBox.TextChanging -= TextBox_TextChanging;
            editor.TextBox.TextChanged -= TextBox_TextChanged;
            editor.TextBox.KeyDown -= TextBox_KeyDown;
            editor.Button.Click -= Button_Click;
            return base.EndEdit();
        }

        protected override RadElement CreateEditorElement()
        {
            return new BrowseEditorElement();
        }

        void TextBox_TextChanging(object sender, TextChangingEventArgs e)
        {
            var args = new ValueChangingEventArgs(e.NewValue) {OldValue = e.OldValue};
            OnValueChanging(args);
            e.Cancel = args.Cancel;
        }

        void TextBox_TextChanged(object sender, EventArgs e)
        {
            OnValueChanged();
        }

        void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            var grid = ((RadElement)sender).ElementTree.Control as RadGridView;
            if (grid != null)
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                    case Keys.Enter:
                    case Keys.Up:
                    case Keys.Down:
                        grid.GridBehavior.ProcessKeyDown(e);
                        break;
                }
            }
        }

        void Button_Click(object sender, EventArgs e)
        {
            endEditOnLostFocus = false;
            var editor = (BrowseEditorElement)EditorElement;
            var dialog = new OpenFileDialog {Filter = filter, FileName = editor.TextBox.Text};
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                editor.TextBox.Text = dialog.FileName;
            }
            endEditOnLostFocus = true;
            ((RadGridView)editor.ElementTree.Control).EndEdit();
        }

        public override Type DataType
        {
            get
            {
                return typeof(string);
            }
        }       
    }
}
