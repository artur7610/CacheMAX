namespace CacheMAX
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.userlist = new System.Windows.Forms.ListBox();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.photolist = new System.Windows.Forms.ListBox();
            this.checkBox_number = new System.Windows.Forms.CheckBox();
            this.checkBox_YYYYMMDD = new System.Windows.Forms.CheckBox();
            this.label_photocount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button_update = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.RootFolder = System.Environment.SpecialFolder.MyComputer;
            // 
            // userlist
            // 
            this.userlist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.userlist.FormattingEnabled = true;
            this.userlist.Location = new System.Drawing.Point(12, 64);
            this.userlist.Name = "userlist";
            this.userlist.Size = new System.Drawing.Size(164, 160);
            this.userlist.TabIndex = 7;
            this.userlist.SelectedIndexChanged += new System.EventHandler(this.listBox2_SelectedIndexChanged);
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.monthCalendar1.Location = new System.Drawing.Point(12, 277);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 8;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(22, 254);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(109, 17);
            this.checkBox1.TabIndex = 9;
            this.checkBox1.Text = "Отсеять по дате";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(636, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 32);
            this.button1.TabIndex = 10;
            this.button1.Text = "Очистить кеш";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(108, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(645, 20);
            this.textBox1.TabIndex = 11;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Location = new System.Drawing.Point(759, 12);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(41, 20);
            this.button3.TabIndex = 12;
            this.button3.Text = "...";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Куда копировать";
            // 
            // photolist
            // 
            this.photolist.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.photolist.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.photolist.FormattingEnabled = true;
            this.photolist.HorizontalScrollbar = true;
            this.photolist.IntegralHeight = false;
            this.photolist.ItemHeight = 100;
            this.photolist.Location = new System.Drawing.Point(182, 76);
            this.photolist.Name = "photolist";
            this.photolist.Size = new System.Drawing.Size(618, 294);
            this.photolist.TabIndex = 6;
            this.photolist.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.photolist_DrawItem);
            this.photolist.SelectedIndexChanged += new System.EventHandler(this.photolist_SelectedIndexChanged);
            this.photolist.MouseDown += new System.Windows.Forms.MouseEventHandler(this.photolist_MouseDown);
            // 
            // checkBox_number
            // 
            this.checkBox_number.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox_number.AutoSize = true;
            this.checkBox_number.Checked = true;
            this.checkBox_number.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_number.Location = new System.Drawing.Point(188, 376);
            this.checkBox_number.Name = "checkBox_number";
            this.checkBox_number.Size = new System.Drawing.Size(132, 17);
            this.checkBox_number.TabIndex = 16;
            this.checkBox_number.Text = "+ порядковый номер";
            this.checkBox_number.UseVisualStyleBackColor = true;
            // 
            // checkBox_YYYYMMDD
            // 
            this.checkBox_YYYYMMDD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox_YYYYMMDD.AutoSize = true;
            this.checkBox_YYYYMMDD.Checked = true;
            this.checkBox_YYYYMMDD.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_YYYYMMDD.Location = new System.Drawing.Point(338, 376);
            this.checkBox_YYYYMMDD.Name = "checkBox_YYYYMMDD";
            this.checkBox_YYYYMMDD.Size = new System.Drawing.Size(189, 17);
            this.checkBox_YYYYMMDD.TabIndex = 17;
            this.checkBox_YYYYMMDD.Text = "+ ГОД.МЕСЯЦ.ДЕНЬ получения";
            this.checkBox_YYYYMMDD.UseVisualStyleBackColor = true;
            // 
            // label_photocount
            // 
            this.label_photocount.AutoSize = true;
            this.label_photocount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_photocount.ForeColor = System.Drawing.Color.Green;
            this.label_photocount.Location = new System.Drawing.Point(303, 38);
            this.label_photocount.Name = "label_photocount";
            this.label_photocount.Size = new System.Drawing.Size(85, 29);
            this.label_photocount.TabIndex = 18;
            this.label_photocount.Text = "label2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Ваш логин в MAX";
            // 
            // button_update
            // 
            this.button_update.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_update.ForeColor = System.Drawing.Color.Red;
            this.button_update.Image = global::CacheMAX.Properties.Resources.icons8_обновить_30;
            this.button_update.Location = new System.Drawing.Point(258, 35);
            this.button_update.Name = "button_update";
            this.button_update.Size = new System.Drawing.Size(39, 39);
            this.button_update.TabIndex = 20;
            this.button_update.UseVisualStyleBackColor = true;
            this.button_update.Click += new System.EventHandler(this.buttonupdate_Click);
            // 
            // button5
            // 
            this.button5.Image = global::CacheMAX.Properties.Resources._unchecked;
            this.button5.Location = new System.Drawing.Point(220, 38);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(32, 32);
            this.button5.TabIndex = 15;
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Image = global::CacheMAX.Properties.Resources._checked;
            this.button4.Location = new System.Drawing.Point(182, 38);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(32, 32);
            this.button4.TabIndex = 14;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Image = global::CacheMAX.Properties.Resources.copyphoto;
            this.button2.Location = new System.Drawing.Point(182, 397);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(618, 42);
            this.button2.TabIndex = 5;
            this.button2.Text = "    Скопировать в целевую папку";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 451);
            this.Controls.Add(this.button_update);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_photocount);
            this.Controls.Add(this.checkBox_YYYYMMDD);
            this.Controls.Add(this.checkBox_number);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.userlist);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.photolist);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Все изображения найденные в кэше MAX";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ListBox userlist;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox photolist;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.CheckBox checkBox_number;
        private System.Windows.Forms.CheckBox checkBox_YYYYMMDD;
        private System.Windows.Forms.Label label_photocount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_update;
    }
}

