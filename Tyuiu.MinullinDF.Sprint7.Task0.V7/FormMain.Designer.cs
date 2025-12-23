namespace Tyuiu.MinullinDF.Sprint7.Task0.V7
{
    partial class FormMain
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
            this.panelTop_MDF = new System.Windows.Forms.Panel();
            this.groupBoxControls_MDF = new System.Windows.Forms.GroupBox();
            this.buttonStats_MDF = new System.Windows.Forms.Button();
            this.buttonSearch_MDF = new System.Windows.Forms.Button();
            this.textBoxSearch_MDF = new System.Windows.Forms.TextBox();
            this.labelSearch_MDF = new System.Windows.Forms.Label();

            this.panelFill_MDF = new System.Windows.Forms.Panel();
            this.dataGridView_MDF = new System.Windows.Forms.DataGridView();

            this.menuStrip_MDF = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItemHelp_MDF = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAbout_MDF = new System.Windows.Forms.ToolStripMenuItem();

            this.toolStrip_MDF = new System.Windows.Forms.ToolStrip();

            this.toolStripButtonNew_MDF = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonOpen_MDF = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonSave_MDF = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1_MDF = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonAdd_MDF = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonDelete_MDF = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2_MDF = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonExit_MDF = new System.Windows.Forms.ToolStripButton();

            this.openFileDialog_MDF = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog_MDF = new System.Windows.Forms.SaveFileDialog();
            this.toolTip_MDF = new System.Windows.Forms.ToolTip(this.components);

            this.panelTop_MDF.SuspendLayout();
            this.groupBoxControls_MDF.SuspendLayout();
            this.panelFill_MDF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_MDF)).BeginInit();
            this.menuStrip_MDF.SuspendLayout();
            this.toolStrip_MDF.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelTop_MDF
            // 
            this.panelTop_MDF.Controls.Add(this.groupBoxControls_MDF);
            this.panelTop_MDF.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop_MDF.Location = new System.Drawing.Point(0, 49);
            this.panelTop_MDF.Name = "panelTop_MDF";
            this.panelTop_MDF.Size = new System.Drawing.Size(984, 100);
            this.panelTop_MDF.TabIndex = 0;

            // 
            // groupBoxControls_MDF
            // 
            this.groupBoxControls_MDF.Controls.Add(this.buttonStats_MDF);
            this.groupBoxControls_MDF.Controls.Add(this.buttonSearch_MDF);
            this.groupBoxControls_MDF.Controls.Add(this.textBoxSearch_MDF);
            this.groupBoxControls_MDF.Controls.Add(this.labelSearch_MDF);
            this.groupBoxControls_MDF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxControls_MDF.Location = new System.Drawing.Point(0, 0);
            this.groupBoxControls_MDF.Name = "groupBoxControls_MDF";
            this.groupBoxControls_MDF.Size = new System.Drawing.Size(984, 100);
            this.groupBoxControls_MDF.TabIndex = 0;
            this.groupBoxControls_MDF.TabStop = false;
            this.groupBoxControls_MDF.Text = "Управление данными";

            // 
            // buttonStats_MDF
            // 
            this.buttonStats_MDF.Location = new System.Drawing.Point(500, 30);
            this.buttonStats_MDF.Name = "buttonStats_MDF";
            this.buttonStats_MDF.Size = new System.Drawing.Size(150, 40);
            this.buttonStats_MDF.TabIndex = 3;
            this.buttonStats_MDF.Text = "Статистика";
            this.toolTip_MDF.SetToolTip(this.buttonStats_MDF, "Показать статистику по дому");
            this.buttonStats_MDF.UseVisualStyleBackColor = true;

            // 
            // buttonSearch_MDF
            // 
            this.buttonSearch_MDF.Location = new System.Drawing.Point(300, 30);
            this.buttonSearch_MDF.Name = "buttonSearch_MDF";
            this.buttonSearch_MDF.Size = new System.Drawing.Size(100, 40);
            this.buttonSearch_MDF.TabIndex = 2;
            this.buttonSearch_MDF.Text = "Найти";
            this.toolTip_MDF.SetToolTip(this.buttonSearch_MDF, "Поиск по фамилии");
            this.buttonSearch_MDF.UseVisualStyleBackColor = true;

            // 
            // textBoxSearch_MDF
            // 
            this.textBoxSearch_MDF.Location = new System.Drawing.Point(80, 40);
            this.textBoxSearch_MDF.Name = "textBoxSearch_MDF";
            this.textBoxSearch_MDF.Size = new System.Drawing.Size(200, 23);
            this.textBoxSearch_MDF.TabIndex = 1;

            // 
            // labelSearch_MDF
            // 
            this.labelSearch_MDF.AutoSize = true;
            this.labelSearch_MDF.Location = new System.Drawing.Point(20, 43);
            this.labelSearch_MDF.Name = "labelSearch_MDF";
            this.labelSearch_MDF.Size = new System.Drawing.Size(45, 15);
            this.labelSearch_MDF.TabIndex = 0;
            this.labelSearch_MDF.Text = "Поиск:";

            // 
            // panelFill_MDF
            // 
            this.panelFill_MDF.Controls.Add(this.dataGridView_MDF);
            this.panelFill_MDF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill_MDF.Location = new System.Drawing.Point(0, 149);
            this.panelFill_MDF.Name = "panelFill_MDF";
            this.panelFill_MDF.Size = new System.Drawing.Size(984, 412);
            this.panelFill_MDF.TabIndex = 1;

            // 
            // dataGridView_MDF
            // 
            this.dataGridView_MDF.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_MDF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_MDF.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_MDF.Name = "dataGridView_MDF";
            this.dataGridView_MDF.Size = new System.Drawing.Size(984, 412);
            this.dataGridView_MDF.TabIndex = 0;

            // 
            // menuStrip_MDF
            // 
            this.menuStrip_MDF.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemHelp_MDF});
            this.menuStrip_MDF.Location = new System.Drawing.Point(0, 0);
            this.menuStrip_MDF.Name = "menuStrip_MDF";
            this.menuStrip_MDF.Size = new System.Drawing.Size(984, 24);
            this.menuStrip_MDF.TabIndex = 2;
            this.menuStrip_MDF.Text = "menuStrip1";

            // 
            // toolStripMenuItemHelp_MDF
            // 
            this.toolStripMenuItemHelp_MDF.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemAbout_MDF});
            this.toolStripMenuItemHelp_MDF.Name = "toolStripMenuItemHelp_MDF";
            this.toolStripMenuItemHelp_MDF.Size = new System.Drawing.Size(65, 20);
            this.toolStripMenuItemHelp_MDF.Text = "Справка";

            // 
            // toolStripMenuItemAbout_MDF
            // 
            this.toolStripMenuItemAbout_MDF.Name = "toolStripMenuItemAbout_MDF";
            this.toolStripMenuItemAbout_MDF.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemAbout_MDF.Text = "О программе";

            // 
            // toolStrip_MDF
            // 
            this.toolStrip_MDF.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonNew_MDF,
            this.toolStripButtonOpen_MDF,
            this.toolStripButtonSave_MDF,
            this.toolStripSeparator1_MDF,
            this.toolStripButtonAdd_MDF,
            this.toolStripButtonDelete_MDF,
            this.toolStripSeparator2_MDF,
            this.toolStripButtonExit_MDF});
            this.toolStrip_MDF.Location = new System.Drawing.Point(0, 24);
            this.toolStrip_MDF.Name = "toolStrip_MDF";
            this.toolStrip_MDF.Size = new System.Drawing.Size(984, 25);
            this.toolStrip_MDF.TabIndex = 3;
            this.toolStrip_MDF.Text = "toolStrip1";

            // 
            // toolStripButtonNew_MDF
            // 
            this.toolStripButtonNew_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonNew_MDF.Name = "toolStripButtonNew_MDF";
            this.toolStripButtonNew_MDF.Size = new System.Drawing.Size(54, 22);
            this.toolStripButtonNew_MDF.Text = "Создать";

            // 
            // toolStripButtonOpen_MDF
            // 
            this.toolStripButtonOpen_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonOpen_MDF.Name = "toolStripButtonOpen_MDF";
            this.toolStripButtonOpen_MDF.Size = new System.Drawing.Size(58, 22);
            this.toolStripButtonOpen_MDF.Text = "Открыть";

            // 
            // toolStripButtonSave_MDF
            // 
            this.toolStripButtonSave_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonSave_MDF.Name = "toolStripButtonSave_MDF";
            this.toolStripButtonSave_MDF.Size = new System.Drawing.Size(69, 22);
            this.toolStripButtonSave_MDF.Text = "Сохранить";

            // 
            // toolStripSeparator1_MDF
            // 
            this.toolStripSeparator1_MDF.Name = "toolStripSeparator1_MDF";
            this.toolStripSeparator1_MDF.Size = new System.Drawing.Size(6, 25);

            // 
            // toolStripButtonAdd_MDF
            // 
            this.toolStripButtonAdd_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonAdd_MDF.Name = "toolStripButtonAdd_MDF";
            this.toolStripButtonAdd_MDF.Size = new System.Drawing.Size(63, 22);
            this.toolStripButtonAdd_MDF.Text = "Добавить";

            // 
            // toolStripButtonDelete_MDF
            // 
            this.toolStripButtonDelete_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDelete_MDF.Name = "toolStripButtonDelete_MDF";
            this.toolStripButtonDelete_MDF.Size = new System.Drawing.Size(55, 22);
            this.toolStripButtonDelete_MDF.Text = "Удалить";

            // 
            // toolStripSeparator2_MDF
            // 
            this.toolStripSeparator2_MDF.Name = "toolStripSeparator2_MDF";
            this.toolStripSeparator2_MDF.Size = new System.Drawing.Size(6, 25);

            // 
            // toolStripButtonExit_MDF
            // 
            this.toolStripButtonExit_MDF.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonExit_MDF.Name = "toolStripButtonExit_MDF";
            this.toolStripButtonExit_MDF.Size = new System.Drawing.Size(45, 22);
            this.toolStripButtonExit_MDF.Text = "Выход";

            // 
            // openFileDialog_MDF
            // 
            this.openFileDialog_MDF.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // 
            // saveFileDialog_MDF
            // 
            this.saveFileDialog_MDF.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panelFill_MDF);
            this.Controls.Add(this.panelTop_MDF);
            this.Controls.Add(this.toolStrip_MDF);
            this.Controls.Add(this.menuStrip_MDF);
            this.MainMenuStrip = this.menuStrip_MDF;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 7 | Вариант 7 | Минуллин Д.Ф.";

            this.panelTop_MDF.ResumeLayout(false);
            this.groupBoxControls_MDF.ResumeLayout(false);
            this.groupBoxControls_MDF.PerformLayout();
            this.panelFill_MDF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_MDF)).EndInit();
            this.menuStrip_MDF.ResumeLayout(false);
            this.menuStrip_MDF.PerformLayout();
            this.toolStrip_MDF.ResumeLayout(false);
            this.toolStrip_MDF.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop_MDF;
        private System.Windows.Forms.Panel panelFill_MDF;
        private System.Windows.Forms.GroupBox groupBoxControls_MDF;
        private System.Windows.Forms.Button buttonStats_MDF;
        private System.Windows.Forms.Button buttonSearch_MDF;
        private System.Windows.Forms.TextBox textBoxSearch_MDF;
        private System.Windows.Forms.Label labelSearch_MDF;
        private System.Windows.Forms.DataGridView dataGridView_MDF;
        private System.Windows.Forms.MenuStrip menuStrip_MDF;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHelp_MDF;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAbout_MDF;

        private System.Windows.Forms.ToolStrip toolStrip_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonNew_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave_MDF;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonAdd_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonDelete_MDF;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2_MDF;
        private System.Windows.Forms.ToolStripButton toolStripButtonExit_MDF;

        private System.Windows.Forms.OpenFileDialog openFileDialog_MDF;
        private System.Windows.Forms.SaveFileDialog saveFileDialog_MDF;
        private System.Windows.Forms.ToolTip toolTip_MDF;
    }
}
