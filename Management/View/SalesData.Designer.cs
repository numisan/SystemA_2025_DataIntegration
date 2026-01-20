namespace Management
{
    partial class SalesData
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
            gbxSerch = new GroupBox();
            label5 = new Label();
            lblPeriod = new Label();
            lblProductCategory = new Label();
            tbxProductName = new TextBox();
            label2 = new Label();
            tbxProductNumber = new TextBox();
            label1 = new Label();
            cbxEtc = new CheckBox();
            cbxDaily_Necessities = new CheckBox();
            cbxEquipment = new CheckBox();
            cbxGroceries = new CheckBox();
            dtp2 = new DateTimePicker();
            dtp1 = new DateTimePicker();
            btnSerch = new Button();
            btnClean = new Button();
            btnNewData = new Button();
            btnEnd = new Button();
            dgvSales = new DataGridView();
            btnSend = new Button();
            gbxSerch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // gbxSerch
            // 
            gbxSerch.Controls.Add(label5);
            gbxSerch.Controls.Add(lblPeriod);
            gbxSerch.Controls.Add(lblProductCategory);
            gbxSerch.Controls.Add(tbxProductName);
            gbxSerch.Controls.Add(label2);
            gbxSerch.Controls.Add(tbxProductNumber);
            gbxSerch.Controls.Add(label1);
            gbxSerch.Controls.Add(cbxEtc);
            gbxSerch.Controls.Add(cbxDaily_Necessities);
            gbxSerch.Controls.Add(cbxEquipment);
            gbxSerch.Controls.Add(cbxGroceries);
            gbxSerch.Controls.Add(dtp2);
            gbxSerch.Controls.Add(dtp1);
            gbxSerch.Location = new Point(12, 23);
            gbxSerch.Name = "gbxSerch";
            gbxSerch.Size = new Size(451, 176);
            gbxSerch.TabIndex = 0;
            gbxSerch.TabStop = false;
            gbxSerch.Text = "検索条件";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic UI", 10F);
            label5.Location = new Point(197, 26);
            label5.Name = "label5";
            label5.Size = new Size(23, 19);
            label5.TabIndex = 12;
            label5.Text = "～";
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(18, 28);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(31, 15);
            lblPeriod.TabIndex = 11;
            lblPeriod.Text = "期間";
            // 
            // lblProductCategory
            // 
            lblProductCategory.AutoSize = true;
            lblProductCategory.Location = new Point(18, 66);
            lblProductCategory.Name = "lblProductCategory";
            lblProductCategory.Size = new Size(55, 15);
            lblProductCategory.TabIndex = 10;
            lblProductCategory.Text = "商品分類";
            // 
            // tbxProductName
            // 
            tbxProductName.Location = new Point(79, 139);
            tbxProductName.MaxLength = 30;
            tbxProductName.Name = "tbxProductName";
            tbxProductName.Size = new Size(252, 23);
            tbxProductName.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 139);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 8;
            label2.Text = "商品名";
            // 
            // tbxProductNumber
            // 
            tbxProductNumber.Location = new Point(79, 102);
            tbxProductNumber.Name = "tbxProductNumber";
            tbxProductNumber.ShortcutsEnabled = false;
            tbxProductNumber.Size = new Size(252, 23);
            tbxProductNumber.TabIndex = 7;
            tbxProductNumber.KeyPress += InputControl;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 102);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 6;
            label1.Text = "商品番号";
            // 
            // cbxEtc
            // 
            cbxEtc.AutoSize = true;
            cbxEtc.Location = new Point(346, 67);
            cbxEtc.Name = "cbxEtc";
            cbxEtc.Size = new Size(81, 19);
            cbxEtc.TabIndex = 5;
            cbxEtc.Text = "その他用品";
            cbxEtc.UseVisualStyleBackColor = true;
            // 
            // cbxDaily_Necessities
            // 
            cbxDaily_Necessities.AutoSize = true;
            cbxDaily_Necessities.Location = new Point(257, 66);
            cbxDaily_Necessities.Name = "cbxDaily_Necessities";
            cbxDaily_Necessities.Size = new Size(74, 19);
            cbxDaily_Necessities.TabIndex = 4;
            cbxDaily_Necessities.Text = "生活用品";
            cbxDaily_Necessities.UseVisualStyleBackColor = true;
            // 
            // cbxEquipment
            // 
            cbxEquipment.AutoSize = true;
            cbxEquipment.Location = new Point(186, 67);
            cbxEquipment.Name = "cbxEquipment";
            cbxEquipment.Size = new Size(50, 19);
            cbxEquipment.TabIndex = 3;
            cbxEquipment.Text = "機器";
            cbxEquipment.UseVisualStyleBackColor = true;
            // 
            // cbxGroceries
            // 
            cbxGroceries.AutoSize = true;
            cbxGroceries.Location = new Point(92, 66);
            cbxGroceries.Name = "cbxGroceries";
            cbxGroceries.Size = new Size(62, 19);
            cbxGroceries.TabIndex = 2;
            cbxGroceries.Text = "食料品";
            cbxGroceries.UseVisualStyleBackColor = true;
            // 
            // dtp2
            // 
            dtp2.Location = new Point(226, 22);
            dtp2.Name = "dtp2";
            dtp2.Size = new Size(129, 23);
            dtp2.TabIndex = 1;
            // 
            // dtp1
            // 
            dtp1.Location = new Point(63, 22);
            dtp1.Name = "dtp1";
            dtp1.Size = new Size(133, 23);
            dtp1.TabIndex = 0;
            // 
            // btnSerch
            // 
            btnSerch.Location = new Point(510, 141);
            btnSerch.Name = "btnSerch";
            btnSerch.Size = new Size(95, 64);
            btnSerch.TabIndex = 1;
            btnSerch.Text = "検索";
            btnSerch.UseVisualStyleBackColor = true;
            btnSerch.Click += btnSearch_Click;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(639, 141);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(89, 63);
            btnClean.TabIndex = 2;
            btnClean.Text = "条件クリア";
            btnClean.UseVisualStyleBackColor = true;
            // 
            // btnNewData
            // 
            btnNewData.Location = new Point(555, 391);
            btnNewData.Name = "btnNewData";
            btnNewData.Size = new Size(75, 43);
            btnNewData.TabIndex = 4;
            btnNewData.Text = "更新";
            btnNewData.UseVisualStyleBackColor = true;
            // 
            // btnEnd
            // 
            btnEnd.Location = new Point(653, 391);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(75, 43);
            btnEnd.TabIndex = 5;
            btnEnd.Text = "閉じる";
            btnEnd.UseVisualStyleBackColor = true;
            btnEnd.Click += btnClose_Click;
            // 
            // dgvSales
            // 
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Location = new Point(12, 221);
            dgvSales.Name = "dgvSales";
            dgvSales.Size = new Size(751, 151);
            dgvSales.TabIndex = 7;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 389);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(127, 45);
            btnSend.TabIndex = 9;
            btnSend.Text = "売上データ送信";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // SalesData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnSend);
            Controls.Add(dgvSales);
            Controls.Add(btnEnd);
            Controls.Add(btnNewData);
            Controls.Add(btnClean);
            Controls.Add(btnSerch);
            Controls.Add(gbxSerch);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SalesData";
            Text = "売上管理";
            Load += SalesData_Load;
            gbxSerch.ResumeLayout(false);
            gbxSerch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbxSerch;
        private CheckBox cbxEtc;
        private CheckBox cbxDaily_Necessities;
        private CheckBox cbxEquipment;
        private CheckBox cbxGroceries;
        private DateTimePicker dtp2;
        private DateTimePicker dtp1;
        private TextBox tbxProductName;
        private Label label2;
        private TextBox tbxProductNumber;
        private Label label1;
        private Button btnSerch;
        private Button btnClean;
        private Label lblPeriod;
        private Label lblProductCategory;
        private Label label5;
        private Button btnNewData;
        private Button btnEnd;
        private DataGridView dgvSales;
        private Button btnSend;
    }
}