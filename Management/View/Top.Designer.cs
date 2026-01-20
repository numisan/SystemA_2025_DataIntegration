namespace Management
{
    partial class Top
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
            btnsale = new Button();
            btnsouju = new Button();
            SuspendLayout();
            // 
            // btnsale
            // 
            btnsale.Location = new Point(121, 136);
            btnsale.Name = "btnsale";
            btnsale.Size = new Size(191, 106);
            btnsale.TabIndex = 0;
            btnsale.Text = "売上管理";
            btnsale.UseVisualStyleBackColor = true;
            btnsale.Click += btnsale_Click;
            // 
            // btnsouju
            // 
            btnsouju.Location = new Point(480, 142);
            btnsouju.Name = "btnsouju";
            btnsouju.Size = new Size(183, 100);
            btnsouju.TabIndex = 1;
            btnsouju.Text = "送受信管理";
            btnsouju.UseVisualStyleBackColor = true;
            btnsouju.Click += btnsouju_Click;
            // 
            // Top
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnsouju);
            Controls.Add(btnsale);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Top";
            Text = "トップ画面";
            ResumeLayout(false);
        }

        #endregion

        private Button btnsale;
        private Button btnsouju;
    }
}