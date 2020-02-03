using Caja.Properties;

namespace Caja.Interfaces
{
    partial class Restaura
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
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Restaura));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            this.RestauraGridControl = new DevExpress.XtraGrid.GridControl();
            this.RestauraBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RestauraGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colFecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSalva = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Restaurar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemButtonEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.ExaminarButton = new DevExpress.XtraEditors.SimpleButton();
            this.Eliminar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemButtonEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit2)).BeginInit();
            this.SuspendLayout();
            // 
            // RestauraGridControl
            // 
            this.RestauraGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.RestauraGridControl.DataSource = this.RestauraBindingSource;
            this.RestauraGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RestauraGridControl.Location = new System.Drawing.Point(0, 0);
            this.RestauraGridControl.MainView = this.RestauraGridView;
            this.RestauraGridControl.Name = "RestauraGridControl";
            this.RestauraGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemButtonEdit1,
            this.repositoryItemButtonEdit2});
            this.RestauraGridControl.ShowOnlyPredefinedDetails = true;
            this.RestauraGridControl.Size = new System.Drawing.Size(1098, 485);
            this.RestauraGridControl.TabIndex = 2;
            this.RestauraGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.RestauraGridView});
            // 
            // RestauraGridView
            // 
            this.RestauraGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.Empty.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.RestauraGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.RestauraGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.RestauraGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.RestauraGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.RestauraGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RestauraGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.RestauraGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.RestauraGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RestauraGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.RestauraGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.RestauraGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.RestauraGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.RestauraGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.RestauraGridView.Appearance.Preview.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.Preview.Options.UseFont = true;
            this.RestauraGridView.Appearance.Preview.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.RestauraGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RestauraGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.Row.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.Row.Options.UseFont = true;
            this.RestauraGridView.Appearance.Row.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.RestauraGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.RestauraGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.RestauraGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colFecha,
            this.colSalva,
            this.Restaurar,
            this.Eliminar});
            this.RestauraGridView.GridControl = this.RestauraGridControl;
            this.RestauraGridView.Name = "RestauraGridView";
            this.RestauraGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.RestauraGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.RestauraGridView.OptionsBehavior.AutoSelectAllInEditor = false;
            this.RestauraGridView.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.RestauraGridView.OptionsBehavior.Editable = false;
            this.RestauraGridView.OptionsBehavior.ReadOnly = true;
            this.RestauraGridView.OptionsCustomization.AllowGroup = false;
            this.RestauraGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.RestauraGridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.RestauraGridView.OptionsDetail.EnableDetailToolTip = true;
            this.RestauraGridView.OptionsDetail.ShowDetailTabs = false;
            this.RestauraGridView.OptionsLayout.Columns.AddNewColumns = false;
            this.RestauraGridView.OptionsLayout.Columns.RemoveOldColumns = false;
            this.RestauraGridView.OptionsNavigation.AutoMoveRowFocus = false;
            this.RestauraGridView.OptionsSelection.InvertSelection = true;
            this.RestauraGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.RestauraGridView.OptionsView.EnableAppearanceOddRow = true;
            this.RestauraGridView.OptionsView.RowAutoHeight = true;
            this.RestauraGridView.OptionsView.ShowGroupPanel = false;
            this.RestauraGridView.OptionsView.ShowViewCaption = true;
            this.RestauraGridView.ViewCaption = " ";
            this.RestauraGridView.ViewCaptionHeight = 40;
            this.RestauraGridView.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.RestauraGridView_RowCellClick);
            // 
            // colFecha
            // 
            this.colFecha.AppearanceCell.Options.UseTextOptions = true;
            this.colFecha.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFecha.AppearanceHeader.Options.UseTextOptions = true;
            this.colFecha.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFecha.Caption = "Fecha";
            this.colFecha.FieldName = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ToolTip = "Fecha y hora  de la Salva";
            this.colFecha.Visible = true;
            this.colFecha.VisibleIndex = 0;
            this.colFecha.Width = 170;
            // 
            // colSalva
            // 
            this.colSalva.AppearanceHeader.Options.UseTextOptions = true;
            this.colSalva.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSalva.Caption = "Fichero de Salva";
            this.colSalva.FieldName = "Salva";
            this.colSalva.Name = "colSalva";
            this.colSalva.OptionsColumn.AllowSize = false;
            this.colSalva.ToolTip = "Fichero de salva";
            this.colSalva.Visible = true;
            this.colSalva.VisibleIndex = 1;
            this.colSalva.Width = 775;
            // 
            // Restaurar
            // 
            this.Restaurar.AppearanceHeader.Options.UseTextOptions = true;
            this.Restaurar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Restaurar.Caption = "Restaurar";
            this.Restaurar.ColumnEdit = this.repositoryItemButtonEdit1;
            this.Restaurar.Name = "Restaurar";
            this.Restaurar.OptionsColumn.FixedWidth = true;
            this.Restaurar.OptionsColumn.ShowCaption = false;
            this.Restaurar.OptionsColumn.ShowInExpressionEditor = false;
            this.Restaurar.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
            this.Restaurar.Visible = true;
            this.Restaurar.VisibleIndex = 2;
            this.Restaurar.Width = 60;
            // 
            // repositoryItemButtonEdit1
            // 
            this.repositoryItemButtonEdit1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.repositoryItemButtonEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::Caja.Properties.Resources.Restaura_32x32, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "Efectuar Restaura", null, null, true)});
            this.repositoryItemButtonEdit1.Name = "repositoryItemButtonEdit1";
            this.repositoryItemButtonEdit1.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemButtonEdit1.ValidateOnEnterKey = true;
            // 
            // ExaminarButton
            // 
            this.ExaminarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ExaminarButton.Image = global::Caja.Properties.Resources.Open_32x32;
            this.ExaminarButton.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.ExaminarButton.Location = new System.Drawing.Point(1017, 2);
            this.ExaminarButton.LookAndFeel.SkinName = "Summer 2008";
            this.ExaminarButton.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ExaminarButton.Name = "ExaminarButton";
            this.ExaminarButton.Size = new System.Drawing.Size(79, 37);
            this.ExaminarButton.TabIndex = 0;
            this.ExaminarButton.ToolTip = "Buscar una Salva en otra localización";
            this.ExaminarButton.Click += new System.EventHandler(this.ExaminarButton_Click);
            // 
            // Eliminar
            // 
            this.Eliminar.AppearanceHeader.Options.UseTextOptions = true;
            this.Eliminar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Eliminar.Caption = "Eliminar";
            this.Eliminar.ColumnEdit = this.repositoryItemButtonEdit2;
            this.Eliminar.FieldName = "Eliminar";
            this.Eliminar.Name = "Eliminar";
            this.Eliminar.OptionsColumn.FixedWidth = true;
            this.Eliminar.OptionsColumn.ShowCaption = false;
            this.Eliminar.OptionsColumn.ShowInExpressionEditor = false;
            this.Eliminar.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
            this.Eliminar.Visible = true;
            this.Eliminar.VisibleIndex = 3;
            this.Eliminar.Width = 60;
            // 
            // repositoryItemButtonEdit2
            // 
            this.repositoryItemButtonEdit2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.repositoryItemButtonEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, ((System.Drawing.Image)(resources.GetObject("repositoryItemButtonEdit2.Buttons"))), new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject2, "Eliminar Salva", null, null, true)});
            this.repositoryItemButtonEdit2.Name = "repositoryItemButtonEdit2";
            this.repositoryItemButtonEdit2.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemButtonEdit2.ValidateOnEnterKey = true;
            // 
            // Restaura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 485);
            this.Controls.Add(this.ExaminarButton);
            this.Controls.Add(this.RestauraGridControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "Restaura";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restaura";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Restaura_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl RestauraGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView RestauraGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colFecha;
        private DevExpress.XtraGrid.Columns.GridColumn colSalva;
        private System.Windows.Forms.BindingSource RestauraBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn Restaurar;
        private DevExpress.XtraEditors.SimpleButton ExaminarButton;
        private DevExpress.XtraGrid.Columns.GridColumn Eliminar;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit2;

    }
}