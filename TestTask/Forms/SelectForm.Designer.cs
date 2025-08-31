namespace TestTask
{
    partial class SelectForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ConfirmSort = new System.Windows.Forms.Button();
            this.BackButton = new System.Windows.Forms.Button();
            this.comboStatus = new System.Windows.Forms.ComboBox();
            this.comboDep = new System.Windows.Forms.ComboBox();
            this.comboPost = new System.Windows.Forms.ComboBox();
            this.textBoxLastName = new System.Windows.Forms.TextBox();
            this.ApplyFilterButton = new System.Windows.Forms.Button();
            this.StatLable = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.checkedListBox = new System.Windows.Forms.CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LightSkyBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.Azure;
            this.dataGridView1.Location = new System.Drawing.Point(12, 140);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(776, 298);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // ConfirmSort
            // 
            this.ConfirmSort.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ConfirmSort.BackColor = System.Drawing.Color.Azure;
            this.ConfirmSort.Location = new System.Drawing.Point(567, 29);
            this.ConfirmSort.Name = "ConfirmSort";
            this.ConfirmSort.Size = new System.Drawing.Size(160, 30);
            this.ConfirmSort.TabIndex = 2;
            this.ConfirmSort.Text = "Применить сортировку";
            this.ConfirmSort.UseVisualStyleBackColor = false;
            this.ConfirmSort.Click += new System.EventHandler(this.ConfirmSort_Click);
            // 
            // BackButton
            // 
            this.BackButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.BackButton.BackColor = System.Drawing.Color.Azure;
            this.BackButton.Location = new System.Drawing.Point(49, 29);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(160, 30);
            this.BackButton.TabIndex = 3;
            this.BackButton.Text = "Назад";
            this.BackButton.UseVisualStyleBackColor = false;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // comboStatus
            // 
            this.comboStatus.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.comboStatus.BackColor = System.Drawing.Color.Azure;
            this.comboStatus.FormattingEnabled = true;
            this.comboStatus.Location = new System.Drawing.Point(49, 104);
            this.comboStatus.Name = "comboStatus";
            this.comboStatus.Size = new System.Drawing.Size(120, 21);
            this.comboStatus.TabIndex = 4;
            // 
            // comboDep
            // 
            this.comboDep.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.comboDep.BackColor = System.Drawing.Color.Azure;
            this.comboDep.FormattingEnabled = true;
            this.comboDep.Location = new System.Drawing.Point(175, 104);
            this.comboDep.Name = "comboDep";
            this.comboDep.Size = new System.Drawing.Size(120, 21);
            this.comboDep.TabIndex = 5;
            // 
            // comboPost
            // 
            this.comboPost.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.comboPost.BackColor = System.Drawing.Color.Azure;
            this.comboPost.FormattingEnabled = true;
            this.comboPost.Location = new System.Drawing.Point(301, 104);
            this.comboPost.Name = "comboPost";
            this.comboPost.Size = new System.Drawing.Size(120, 21);
            this.comboPost.TabIndex = 6;
            // 
            // textBoxLastName
            // 
            this.textBoxLastName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBoxLastName.BackColor = System.Drawing.Color.Azure;
            this.textBoxLastName.Location = new System.Drawing.Point(427, 104);
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new System.Drawing.Size(120, 20);
            this.textBoxLastName.TabIndex = 7;
            // 
            // ApplyFilterButton
            // 
            this.ApplyFilterButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ApplyFilterButton.BackColor = System.Drawing.Color.Azure;
            this.ApplyFilterButton.Location = new System.Drawing.Point(567, 95);
            this.ApplyFilterButton.Name = "ApplyFilterButton";
            this.ApplyFilterButton.Size = new System.Drawing.Size(160, 30);
            this.ApplyFilterButton.TabIndex = 8;
            this.ApplyFilterButton.Text = "Применить фильтры";
            this.ApplyFilterButton.UseVisualStyleBackColor = false;
            this.ApplyFilterButton.Click += new System.EventHandler(this.ApplyFilterButton_Click);
            // 
            // StatLable
            // 
            this.StatLable.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.StatLable.AutoSize = true;
            this.StatLable.Location = new System.Drawing.Point(68, 87);
            this.StatLable.Name = "StatLable";
            this.StatLable.Size = new System.Drawing.Size(62, 13);
            this.StatLable.TabIndex = 9;
            this.StatLable.Text = "По статусу";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(205, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "По отделу";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(324, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "По должности";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(452, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = " По фамилии";
            // 
            // checkedListBox
            // 
            this.checkedListBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.checkedListBox.BackColor = System.Drawing.Color.Azure;
            this.checkedListBox.FormattingEnabled = true;
            this.checkedListBox.Items.AddRange(new object[] {
            "\"ФИО\"",
            "\"Наименование статуса\"",
            "\"Наименование отдела\"",
            "\"Наименование должности\"",
            "\"Дата приема\"",
            "\"Дата увольнения\""});
            this.checkedListBox.Location = new System.Drawing.Point(275, 12);
            this.checkedListBox.Name = "checkedListBox";
            this.checkedListBox.Size = new System.Drawing.Size(220, 64);
            this.checkedListBox.TabIndex = 13;
            // 
            // SelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.checkedListBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.StatLable);
            this.Controls.Add(this.ApplyFilterButton);
            this.Controls.Add(this.textBoxLastName);
            this.Controls.Add(this.comboPost);
            this.Controls.Add(this.comboDep);
            this.Controls.Add(this.comboStatus);
            this.Controls.Add(this.BackButton);
            this.Controls.Add(this.ConfirmSort);
            this.Controls.Add(this.dataGridView1);
            this.Name = "SelectForm";
            this.Text = "Form3";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SelectForm_FormClosed);
            this.Load += new System.EventHandler(this.SelectForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button ConfirmSort;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.ComboBox comboStatus;
        private System.Windows.Forms.ComboBox comboDep;
        private System.Windows.Forms.ComboBox comboPost;
        private System.Windows.Forms.TextBox textBoxLastName;
        private System.Windows.Forms.Button ApplyFilterButton;
        private System.Windows.Forms.Label StatLable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckedListBox checkedListBox;
    }
}