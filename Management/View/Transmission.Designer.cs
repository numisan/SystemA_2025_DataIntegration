namespace Management
{
    partial class Transmission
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
            button2 = new Button();
            button1 = new Button();
            GBXcategory = new GroupBox();
            lblKara = new Label();
            cbxIjo = new CheckBox();
            cbxSaiso = new CheckBox();
            cbxSyori = new CheckBox();
            lblkikan = new Label();
            lblClassification = new Label();
            label2 = new Label();
            lblStetas = new Label();
            cbxJusin = new CheckBox();
            cbxSosin = new CheckBox();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            lblSale = new Label();
            button4 = new Button();
            button5 = new Button();
            dataGridView1 = new DataGridView();
            GBXcategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(611, 158);
            button2.Name = "button2";
            button2.Size = new Size(89, 58);
            button2.TabIndex = 5;
            button2.Text = "条件クリア";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(489, 152);
            button1.Name = "button1";
            button1.Size = new Size(95, 64);
            button1.TabIndex = 4;
            button1.Text = "検索";
            button1.UseVisualStyleBackColor = true;
            // 
            // GBXcategory
            // 
            GBXcategory.Controls.Add(lblKara);
            GBXcategory.Controls.Add(cbxIjo);
            GBXcategory.Controls.Add(cbxSaiso);
            GBXcategory.Controls.Add(cbxSyori);
            GBXcategory.Controls.Add(lblkikan);
            GBXcategory.Controls.Add(lblClassification);
            GBXcategory.Controls.Add(label2);
            GBXcategory.Controls.Add(lblStetas);
            GBXcategory.Controls.Add(cbxJusin);
            GBXcategory.Controls.Add(cbxSosin);
            GBXcategory.Controls.Add(dateTimePicker2);
            GBXcategory.Controls.Add(dateTimePicker1);
            GBXcategory.Location = new Point(21, 45);
            GBXcategory.Name = "GBXcategory";
            GBXcategory.Size = new Size(451, 176);
            GBXcategory.TabIndex = 3;
            GBXcategory.TabStop = false;
            GBXcategory.Text = "検索条件";
            // 
            // lblKara
            // 
            lblKara.AutoSize = true;
            lblKara.Font = new Font("Yu Gothic UI", 10F);
            lblKara.Location = new Point(194, 26);
            lblKara.Name = "lblKara";
            lblKara.Size = new Size(23, 19);
            lblKara.TabIndex = 15;
            lblKara.Text = "～";
            // 
            // cbxIjo
            // 
            cbxIjo.AutoSize = true;
            cbxIjo.Location = new Point(301, 107);
            cbxIjo.Name = "cbxIjo";
            cbxIjo.Size = new Size(50, 19);
            cbxIjo.TabIndex = 14;
            cbxIjo.Text = "異常";
            cbxIjo.UseVisualStyleBackColor = true;
            // 
            // cbxSaiso
            // 
            cbxSaiso.AutoSize = true;
            cbxSaiso.Location = new Point(207, 107);
            cbxSaiso.Name = "cbxSaiso";
            cbxSaiso.Size = new Size(71, 19);
            cbxSaiso.TabIndex = 13;
            cbxSaiso.Text = "再送待ち";
            cbxSaiso.UseVisualStyleBackColor = true;
            // 
            // cbxSyori
            // 
            cbxSyori.AutoSize = true;
            cbxSyori.Location = new Point(97, 107);
            cbxSyori.Name = "cbxSyori";
            cbxSyori.Size = new Size(73, 19);
            cbxSyori.TabIndex = 12;
            cbxSyori.Text = "処理済み";
            cbxSyori.UseVisualStyleBackColor = true;
            // 
            // lblkikan
            // 
            lblkikan.AutoSize = true;
            lblkikan.Location = new Point(18, 28);
            lblkikan.Name = "lblkikan";
            lblkikan.Size = new Size(31, 15);
            lblkikan.TabIndex = 11;
            lblkikan.Text = "期間";
            // 
            // lblClassification
            // 
            lblClassification.AutoSize = true;
            lblClassification.Location = new Point(18, 66);
            lblClassification.Name = "lblClassification";
            lblClassification.Size = new Size(31, 15);
            lblClassification.TabIndex = 10;
            lblClassification.Text = "分類";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 139);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 8;
            // 
            // lblStetas
            // 
            lblStetas.AutoSize = true;
            lblStetas.Location = new Point(18, 102);
            lblStetas.Name = "lblStetas";
            lblStetas.Size = new Size(51, 15);
            lblStetas.TabIndex = 6;
            lblStetas.Text = "ステータス";
            // 
            // cbxJusin
            // 
            cbxJusin.AutoSize = true;
            cbxJusin.Location = new Point(186, 67);
            cbxJusin.Name = "cbxJusin";
            cbxJusin.Size = new Size(50, 19);
            cbxJusin.TabIndex = 3;
            cbxJusin.Text = "受信";
            cbxJusin.UseVisualStyleBackColor = true;
            // 
            // cbxSosin
            // 
            cbxSosin.AutoSize = true;
            cbxSosin.Location = new Point(92, 66);
            cbxSosin.Name = "cbxSosin";
            cbxSosin.Size = new Size(50, 19);
            cbxSosin.TabIndex = 2;
            cbxSosin.Text = "送信";
            cbxSosin.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(223, 22);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(122, 23);
            dateTimePicker2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(63, 22);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(125, 23);
            dateTimePicker1.TabIndex = 0;
            // 
            // lblSale
            // 
            lblSale.AutoSize = true;
            lblSale.Font = new Font("Yu Gothic UI", 11F);
            lblSale.Location = new Point(12, 9);
            lblSale.Name = "lblSale";
            lblSale.Size = new Size(69, 20);
            lblSale.TabIndex = 7;
            lblSale.Text = "売上管理";
            // 
            // button4
            // 
            button4.Location = new Point(570, 404);
            button4.Name = "button4";
            button4.Size = new Size(75, 45);
            button4.TabIndex = 9;
            button4.Text = "更新";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(678, 404);
            button5.Name = "button5";
            button5.Size = new Size(75, 45);
            button5.TabIndex = 10;
            button5.Text = "閉じる";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnClose_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(21, 237);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(732, 148);
            dataGridView1.TabIndex = 11;
            // 
            // Transmission
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(dataGridView1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(lblSale);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(GBXcategory);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Transmission";
            Text = "送受信管理";
            Load += Transmission_Load;
            GBXcategory.ResumeLayout(false);
            GBXcategory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private GroupBox GBXcategory;
        private Label lblkikan;
        private Label lblClassification;
        private Label label2;
        private Label lblStetas;
        private CheckBox cbxJusin;
        private CheckBox cbxSosin;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private CheckBox cbxIjo;
        private CheckBox cbxSaiso;
        private CheckBox cbxSyori;
        private Label lblSale;
        private Label lblKara;
        private Button button4;
        private Button button5;
        private DataGridView dataGridView1;
    }
}