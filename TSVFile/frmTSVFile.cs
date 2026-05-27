using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ReadTSVFile
{
    public partial class frmTSVFile : Form
    {
        // 共用欄位成員
        private WordCollection _WordList = new WordCollection();
        private frmAbout about = new frmAbout();

        public frmTSVFile()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 表單載入事件：設定預設狀態列文字
        /// </summary>
        private void frmTSVFile_Load(object sender, EventArgs e)
        {
            tsslMessage.Text = "請開啟檔案";
        }

        /// <summary>
        /// 開啟檔案選單項目按下事件：開啟 TSV 檔案對話框並載入資料
        /// </summary>
        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "TSV files (*.tsv)|*.tsv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.Title = "開啟檔案";
            ofd.InitialDirectory = Application.StartupPath;

            DialogResult dr = ofd.ShowDialog(this);
            if (dr == DialogResult.OK)
            {
                // 使用 UTF-8 編碼讀取（支援音標等特殊字元）
                string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);

                // 載入解析後的資料到集合
                _WordList.LoadFromStringArray(lines);

                // 更新 ListView 顯示
                UpdateListView();

                // 更新狀態列訊息
                tsslMessage.Text = $"{_WordList.Count} 單字載入完成";
            }
        }

        /// <summary>
        /// 使用已載入的單字集合重新填充 ListView
        /// </summary>
        private void UpdateListView()
        {
            lvwWord.BeginUpdate(); // 暫停重繪以提升效能
            lvwWord.Items.Clear(); // 清除所有舊的 ListView 項目

            foreach (WordItem item in _WordList)
            {
                ListViewItem lvi = new ListViewItem(item.Word);
                lvi.SubItems.Add(item.Phonogram);
                lvi.SubItems.Add(item.SoundPath);
                lvi.SubItems.Add(item.Explain);
                lvwWord.Items.Add(lvi);
            }

            lvwWord.EndUpdate(); // 恢復重繪
        }

        /// <summary>
        /// 關於選單項目按下事件：顯示組件資訊對話框
        /// </summary>
        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            about.ShowDialog(this);
        }

        /// <summary>
        /// 離開選單項目按下事件：關閉應用程式
        /// </summary>
        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 表單關閉前確認事件：詢問使用者是否確認離開
        /// </summary>
        private void frmTSVFile_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("確定要離開嗎?", "離開",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true; // 取消關閉事件
            }
        }
    }
}
