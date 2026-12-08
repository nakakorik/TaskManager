
namespace TaskManager_new
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textBoxName = new System.Windows.Forms.TextBox();
            numericPriority = new System.Windows.Forms.NumericUpDown();
            buttonAdd = new System.Windows.Forms.Button();
            comboBoxFilter = new System.Windows.Forms.ComboBox();
            listBoxTasks = new System.Windows.Forms.ListBox();
            labelName = new System.Windows.Forms.Label();
            labelPriority = new System.Windows.Forms.Label();
            labelFilter = new System.Windows.Forms.Label();
            btn_Done = new System.Windows.Forms.Button();
            btn_Delete = new System.Windows.Forms.Button();
            LB_Log = new System.Windows.Forms.ListBox();
            lbl_Stats = new System.Windows.Forms.Label();
            lbl_Status = new System.Windows.Forms.Label();
            chbx_Notifycation = new System.Windows.Forms.CheckBox();
            contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
            labelTaskType = new System.Windows.Forms.Label();
            comboBoxTaskType = new System.Windows.Forms.ComboBox();
            labelSort = new System.Windows.Forms.Label();
            comboBoxSort = new System.Windows.Forms.ComboBox();
            labelTheme = new System.Windows.Forms.Label();
            comboBoxTheme = new System.Windows.Forms.ComboBox();
            chbx_AdminMode = new System.Windows.Forms.CheckBox();
            labelReport = new System.Windows.Forms.Label();
            comboBoxReportFormat = new System.Windows.Forms.ComboBox();
            comboBoxReportDevice = new System.Windows.Forms.ComboBox();
            btn_Report = new System.Windows.Forms.Button();
            checkBoxHasDeadline = new System.Windows.Forms.CheckBox();
            dateTimePickerDeadline = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)numericPriority).BeginInit();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new System.Drawing.Point(149, 21);
            textBoxName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new System.Drawing.Size(220, 27);
            textBoxName.TabIndex = 1;
            // 
            // numericPriority
            // 
            numericPriority.Location = new System.Drawing.Point(149, 62);
            numericPriority.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            numericPriority.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericPriority.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericPriority.Name = "numericPriority";
            numericPriority.Size = new System.Drawing.Size(69, 27);
            numericPriority.TabIndex = 3;
            numericPriority.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new System.Drawing.Point(240, 59);
            buttonAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new System.Drawing.Size(131, 38);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxFilter.Location = new System.Drawing.Point(149, 109);
            comboBoxFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new System.Drawing.Size(220, 28);
            comboBoxFilter.TabIndex = 6;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;
            // 
            // listBoxTasks
            // 
            listBoxTasks.FormattingEnabled = true;
            listBoxTasks.Location = new System.Drawing.Point(15, 151);
            listBoxTasks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            listBoxTasks.Name = "listBoxTasks";
            listBoxTasks.Size = new System.Drawing.Size(517, 344);
            listBoxTasks.TabIndex = 7;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new System.Drawing.Point(15, 25);
            labelName.Name = "labelName";
            labelName.Size = new System.Drawing.Size(132, 20);
            labelName.TabIndex = 0;
            labelName.Text = "Название задачи:";
            // 
            // labelPriority
            // 
            labelPriority.AutoSize = true;
            labelPriority.Location = new System.Drawing.Point(15, 65);
            labelPriority.Name = "labelPriority";
            labelPriority.Size = new System.Drawing.Size(88, 20);
            labelPriority.TabIndex = 2;
            labelPriority.Text = "Приоритет:";
            // 
            // labelFilter
            // 
            labelFilter.AutoSize = true;
            labelFilter.Location = new System.Drawing.Point(15, 112);
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new System.Drawing.Size(63, 20);
            labelFilter.TabIndex = 5;
            labelFilter.Text = "Фильтр:";
            // 
            // btn_Done
            // 
            btn_Done.Location = new System.Drawing.Point(18, 521);
            btn_Done.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btn_Done.Name = "btn_Done";
            btn_Done.Size = new System.Drawing.Size(108, 29);
            btn_Done.TabIndex = 8;
            btn_Done.Text = "Выполнить";
            btn_Done.UseVisualStyleBackColor = true;
            btn_Done.Click += btn_Done_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new System.Drawing.Point(143, 521);
            btn_Delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new System.Drawing.Size(91, 29);
            btn_Delete.TabIndex = 9;
            btn_Delete.Text = "Удалить";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // LB_Log
            // 
            LB_Log.FormattingEnabled = true;
            LB_Log.Location = new System.Drawing.Point(544, 151);
            LB_Log.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            LB_Log.Name = "LB_Log";
            LB_Log.Size = new System.Drawing.Size(498, 344);
            LB_Log.TabIndex = 10;
            // 
            // lbl_Stats
            // 
            lbl_Stats.AutoSize = true;
            lbl_Stats.Location = new System.Drawing.Point(15, 576);
            lbl_Stats.Name = "lbl_Stats";
            lbl_Stats.Size = new System.Drawing.Size(337, 20);
            lbl_Stats.TabIndex = 11;
            lbl_Stats.Text = "Статистика появится после добавления задачи";
            // 
            // lbl_Status
            // 
            lbl_Status.AutoSize = true;
            lbl_Status.Location = new System.Drawing.Point(18, 737);
            lbl_Status.Name = "lbl_Status";
            lbl_Status.Size = new System.Drawing.Size(121, 20);
            lbl_Status.TabIndex = 12;
            lbl_Status.Text = "Готово к работе";
            // 
            // chbx_Notifycation
            // 
            chbx_Notifycation.AutoSize = true;
            chbx_Notifycation.Checked = true;
            chbx_Notifycation.CheckState = System.Windows.Forms.CheckState.Checked;
            chbx_Notifycation.Location = new System.Drawing.Point(680, 111);
            chbx_Notifycation.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            chbx_Notifycation.Name = "chbx_Notifycation";
            chbx_Notifycation.Size = new System.Drawing.Size(195, 24);
            chbx_Notifycation.TabIndex = 13;
            chbx_Notifycation.Text = "Включить уведомления";
            chbx_Notifycation.UseVisualStyleBackColor = true;
            chbx_Notifycation.CheckedChanged += chbx_Notifycation_CheckedChanged;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // labelTaskType
            // 
            labelTaskType.AutoSize = true;
            labelTaskType.Location = new System.Drawing.Point(387, 25);
            labelTaskType.Name = "labelTaskType";
            labelTaskType.Size = new System.Drawing.Size(90, 20);
            labelTaskType.TabIndex = 24;
            labelTaskType.Text = "Тип задачи:";
            // 
            // comboBoxTaskType
            // 
            comboBoxTaskType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTaskType.Location = new System.Drawing.Point(481, 21);
            comboBoxTaskType.Name = "comboBoxTaskType";
            comboBoxTaskType.Size = new System.Drawing.Size(178, 28);
            comboBoxTaskType.TabIndex = 14;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new System.Drawing.Point(387, 65);
            labelSort.Name = "labelSort";
            labelSort.Size = new System.Drawing.Size(95, 20);
            labelSort.TabIndex = 23;
            labelSort.Text = "Сортировка:";
            // 
            // comboBoxSort
            // 
            comboBoxSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxSort.Location = new System.Drawing.Point(481, 62);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new System.Drawing.Size(178, 28);
            comboBoxSort.TabIndex = 15;
            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            // 
            // labelTheme
            // 
            labelTheme.AutoSize = true;
            labelTheme.Location = new System.Drawing.Point(680, 25);
            labelTheme.Name = "labelTheme";
            labelTheme.Size = new System.Drawing.Size(65, 20);
            labelTheme.TabIndex = 22;
            labelTheme.Text = "Тема UI:";
            // 
            // comboBoxTheme
            // 
            comboBoxTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTheme.Location = new System.Drawing.Point(751, 21);
            comboBoxTheme.Name = "comboBoxTheme";
            comboBoxTheme.Size = new System.Drawing.Size(178, 28);
            comboBoxTheme.TabIndex = 16;
            comboBoxTheme.SelectedIndexChanged += comboBoxTheme_SelectedIndexChanged;
            // 
            // chbx_AdminMode
            // 
            chbx_AdminMode.AutoSize = true;
            chbx_AdminMode.Checked = true;
            chbx_AdminMode.CheckState = System.Windows.Forms.CheckState.Checked;
            chbx_AdminMode.Location = new System.Drawing.Point(680, 64);
            chbx_AdminMode.Name = "chbx_AdminMode";
            chbx_AdminMode.Size = new System.Drawing.Size(135, 24);
            chbx_AdminMode.TabIndex = 17;
            chbx_AdminMode.Text = "Режим админа";
            chbx_AdminMode.UseVisualStyleBackColor = true;
            chbx_AdminMode.CheckedChanged += chbx_AdminMode_CheckedChanged;
            // 
            // labelReport
            // 
            labelReport.AutoSize = true;
            labelReport.Location = new System.Drawing.Point(481, 525);
            labelReport.Name = "labelReport";
            labelReport.Size = new System.Drawing.Size(51, 20);
            labelReport.TabIndex = 21;
            labelReport.Text = "Отчёт:";
            // 
            // comboBoxReportFormat
            // 
            comboBoxReportFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxReportFormat.Location = new System.Drawing.Point(591, 521);
            comboBoxReportFormat.Name = "comboBoxReportFormat";
            comboBoxReportFormat.Size = new System.Drawing.Size(129, 28);
            comboBoxReportFormat.TabIndex = 18;
            // 
            // comboBoxReportDevice
            // 
            comboBoxReportDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxReportDevice.Location = new System.Drawing.Point(729, 521);
            comboBoxReportDevice.Name = "comboBoxReportDevice";
            comboBoxReportDevice.Size = new System.Drawing.Size(125, 28);
            comboBoxReportDevice.TabIndex = 19;
            // 
            // btn_Report
            // 
            btn_Report.Location = new System.Drawing.Point(862, 520);
            btn_Report.Name = "btn_Report";
            btn_Report.Size = new System.Drawing.Size(116, 30);
            btn_Report.TabIndex = 20;
            btn_Report.Text = "Сформировать";
            btn_Report.UseVisualStyleBackColor = true;
            btn_Report.Click += btn_Report_Click;
            // 
            // checkBoxHasDeadline
            // 
            checkBoxHasDeadline.AutoSize = true;
            checkBoxHasDeadline.Location = new System.Drawing.Point(387, 111);
            checkBoxHasDeadline.Name = "checkBoxHasDeadline";
            checkBoxHasDeadline.Size = new System.Drawing.Size(120, 24);
            checkBoxHasDeadline.TabIndex = 100;
            checkBoxHasDeadline.Text = "Указать срок";
            checkBoxHasDeadline.UseVisualStyleBackColor = true;
            checkBoxHasDeadline.CheckedChanged += checkBoxHasDeadline_CheckedChanged;
            // 
            // dateTimePickerDeadline
            // 
            dateTimePickerDeadline.Enabled = false;
            dateTimePickerDeadline.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dateTimePickerDeadline.Location = new System.Drawing.Point(507, 108);
            dateTimePickerDeadline.Name = "dateTimePickerDeadline";
            dateTimePickerDeadline.Size = new System.Drawing.Size(130, 27);
            dateTimePickerDeadline.TabIndex = 101;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1054, 766);
            Controls.Add(btn_Report);
            Controls.Add(comboBoxReportDevice);
            Controls.Add(comboBoxReportFormat);
            Controls.Add(labelReport);
            Controls.Add(chbx_AdminMode);
            Controls.Add(comboBoxTheme);
            Controls.Add(labelTheme);
            Controls.Add(comboBoxSort);
            Controls.Add(labelSort);
            Controls.Add(comboBoxTaskType);
            Controls.Add(labelTaskType);
            Controls.Add(chbx_Notifycation);
            Controls.Add(lbl_Status);
            Controls.Add(lbl_Stats);
            Controls.Add(LB_Log);
            Controls.Add(btn_Delete);
            Controls.Add(btn_Done);
            Controls.Add(labelName);
            Controls.Add(textBoxName);
            Controls.Add(labelPriority);
            Controls.Add(numericPriority);
            Controls.Add(buttonAdd);
            Controls.Add(labelFilter);
            Controls.Add(comboBoxFilter);
            Controls.Add(listBoxTasks);
            Controls.Add(checkBoxHasDeadline);
            Controls.Add(dateTimePickerDeadline);
            Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            Text = "Менеджер задач";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericPriority).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.NumericUpDown numericPriority;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.Button btn_Done;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.ListBox LB_Log;
        private System.Windows.Forms.Label lbl_Stats;
        private System.Windows.Forms.Label lbl_Status;
        private System.Windows.Forms.CheckBox chbx_Notifycation;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label labelTaskType;
        private System.Windows.Forms.ComboBox comboBoxTaskType;
        private System.Windows.Forms.Label labelSort;
        private System.Windows.Forms.ComboBox comboBoxSort;
        private System.Windows.Forms.Label labelTheme;
        private System.Windows.Forms.ComboBox comboBoxTheme;
        private System.Windows.Forms.CheckBox chbx_AdminMode;
        private System.Windows.Forms.Label labelReport;
        private System.Windows.Forms.ComboBox comboBoxReportFormat;
        private System.Windows.Forms.ComboBox comboBoxReportDevice;
        private System.Windows.Forms.Button btn_Report;
        private System.Windows.Forms.CheckBox checkBoxHasDeadline;
        private System.Windows.Forms.DateTimePicker dateTimePickerDeadline;
    }
}
