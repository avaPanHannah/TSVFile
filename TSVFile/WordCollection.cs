using System.Collections.ObjectModel;

namespace ReadTSVFile
{
    /// <summary>
    /// 繼承自 Collection&lt;WordItem&gt; 的自訂集合類別，用於管理單字卡片集合
    /// </summary>
    public class WordCollection : Collection<WordItem>
    {
        /// <summary>
        /// 從字串陣列載入 TSV 資料到集合中
        /// </summary>
        /// <param name="lines">包含 TSV 格式資料的字串陣列（WordCards.txt 的每一行）</param>
        public void LoadFromStringArray(string[] lines)
        {
            this.Clear();
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    WordItem item = new WordItem(line);
                    this.Add(item);
                }
            }
        }
    }
}
