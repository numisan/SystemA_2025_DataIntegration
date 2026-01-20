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
    public partial class SalesData : Form
    {
        public SalesData()
        {
            InitializeComponent();
        }

        private void SalesData_Load(object sender, EventArgs e)
        {
            // カラム数を指定
            dgvSales.ColumnCount = 7;

            // カラム名を指定
            dgvSales.Columns[0].HeaderText = "販売日時";
            dgvSales.Columns[1].HeaderText = "分類";
            dgvSales.Columns[2].HeaderText = "商品番号";
            dgvSales.Columns[3].HeaderText = "商品名";
            dgvSales.Columns[4].HeaderText = "売上数量";
            dgvSales.Columns[5].HeaderText = "割引適用額";
            dgvSales.Columns[6].HeaderText = "売上額";

            // データを追加
            dgvSales.Rows.Add("国語", 90, "田中　一郎", "A");
            dgvSales.Rows.Add("数学", 50, "鈴木　二郎", "A");
            dgvSales.Rows.Add("英語", 90, "佐藤　三郎", "B");

            // 検索条件の初期化
            InitializeSearchConditions();
        }


        /// <summary>
        /// 数値入力宣言
        /// </summary>
        private void InputControl(object sender, KeyPressEventArgs e)
        {
            // 数値以外の入力を禁止
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            // --- 1. 入力チェック ---
            // 期間の前後関係チェック
            if (dtp1.Value.Date > dtp2.Value.Date)
            {
                MessageBox.Show("開始年月は終了年月以前に設定してください。");
                return;
            }

            // 商品分類のチェック状態取得
            var categories = new List<string>();
            if (cbxGroceries.Checked) categories.Add("'食料品'");
            if (cbxEquipment.Checked) categories.Add("'機器'");
            if (cbxDaily_Necessities.Checked) categories.Add("'生活用品'");
            if (cbxEtc.Checked) categories.Add("'その他用品'");

            if (categories.Count == 0)
            {
                MessageBox.Show("商品分類を1つ以上選択してください。");
                return;
            }

            // --- 2. SQLの組み立て (商品マスタとの結合を想定) ---
            // ※商品マスタテーブルが未作成でも、構造を先に定義しておきます
            string sql = $@"
                SELECT 
                    S.SalesDate AS 販売日時,
                    M.Category AS 分類,
                    S.ProductCode AS 商品番号,
                    M.ProductName AS 商品名,
                    S.Quantity AS 売上数量,
                    S.DiscountAmount AS 割引適用額,
                    (M.Price * S.Quantity) - S.DiscountAmount AS 売上額
                FROM SalesTable S
                INNER JOIN ProductMaster M 
                    ON S.ProductCode = M.ProductCode 
                    AND S.SalesMonth = M.TargetMonth
                WHERE S.SalesMonth BETWEEN @Start AND @End
                AND M.Category IN ({string.Join(",", categories)})";

            // 商品番号（入力がある場合のみ追加）
            if (!string.IsNullOrEmpty(tbxProductNumber.Text))
            {
                sql += " AND S.ProductCode = @ProductCode";
            }
            // 商品名（入力がある場合のみ追加）
            if (!string.IsNullOrEmpty(tbxProductName.Text))
            {
                sql += " AND M.ProductName LIKE @ProductName";
            }

            // --- 3. 実行と表示制御 ---
            try
            {
                // ここでDB接続・データ取得処理を実行（別途実装）
                // bool success = FillDataGridView(sql); 

                // 成功した場合のみ送信・更新ボタンを活性化
                btnSend.Enabled = true;
                btnNewData.Enabled = true;
            }
            catch (Exception ex)
            {
                // ログ出力（後ほど共通機能を実装）
                MessageBox.Show("データの取得中にエラーが発生しました。");
            }
        }//btnSearch_Click

        /// <summary>
        /// 閉じるボタン処理
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 検索条件の初期化
        /// </summary>
        private void InitializeSearchConditions()
        {
            // 1. 期間を現在年月に設定 (既出のDateTimePickerロジック)
            dtp1.Value = DateTime.Now;
            dtp2.Value = DateTime.Now;

            // 2. 商品分類の全項目にチェックを入れる
            cbxGroceries.Checked = true;    // 食料品
            cbxEquipment.Checked = true; // 機器
            cbxDaily_Necessities.Checked = true;    // 生活用品
            cbxEtc.Checked = true;   // その他用品

            // 3. 商品番号と商品名をクリア
            tbxProductNumber.Text = "";
            tbxProductName.Text = "";
        }

    }//class SalesData
}
