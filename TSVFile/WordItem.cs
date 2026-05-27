using System;
using System.Linq;

namespace ReadTSVFile
{
    /// <summary>
    /// 代表一個單字卡片項目，從 TSV 格式的一行文字解析而來
    /// </summary>
    public class WordItem
    {
        public string Word { get; set; }
        public string Phonogram { get; set; }
        public string SoundPath { get; set; }
        public string Explain { get; set; }

        /// <summary>
        /// WordItem 建構子：解析一行 TSV 格式文字
        /// </summary>
        /// <param name="str">TSV 格式的一行文字資料</param>
        public WordItem(string str)
        {
            // 使用 Tab 分隔符號 (\t) 分割各欄位
            string[] strLists = str.Split('\t');
            if (strLists.Length >= 3)
            {
                Word = strLists[0];
                Phonogram = strLists[1];
                SoundPath = strLists[2];
                // 將第 3 個索引之後的所有欄位合併為解釋欄位（含字根分析與定義）
                Explain = string.Join(Environment.NewLine, strLists.Skip(3));
            }
        }

        /// <summary>
        /// 覆寫 ToString()，直接返回單字
        /// </summary>
        public override string ToString()
        {
            return Word;
        }
    }
}
