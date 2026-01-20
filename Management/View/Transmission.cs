using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Management
{
    public partial class Transmission : Form
    {
        public Transmission()
        {
            InitializeComponent();
        }

        private void Transmission_Load(object sender, EventArgs e)
        {
            // カラム数を指定
            dataGridView1.ColumnCount = 5;

            // カラム名を指定
            dataGridView1.Columns[0].HeaderText = "処理日時";
            dataGridView1.Columns[1].HeaderText = "分類";
            dataGridView1.Columns[2].HeaderText = "ファイル名";
            dataGridView1.Columns[3].HeaderText = "ステータス";
            dataGridView1.Columns[4].HeaderText = "出力メッセージ";

            // データを追加 サンプル
            dataGridView1.Rows.Add("国語", 90, "田中　一郎", "A");
            dataGridView1.Rows.Add("数学", 50, "鈴木　二郎", "A");
            dataGridView1.Rows.Add("英語", 90, "佐藤　三郎", "B");
        }//Load



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }//class
}
