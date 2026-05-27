# TSVFile
寫好了 WordItem 類別，能用 Tab 鍵自動把文字檔裡的單字、音標、音檔路徑和解釋拆開；並用 WordCollection 把它們存成一整組清單。

讀取 TSV 檔：做了一個「開啟檔案」的視窗，可以用 UTF-8 編碼讀入單字文字檔（確保音標顯示正常）。

畫面呈現與優化：用 ListView 控制項把讀進來的單字清單漂亮地秀在畫面上，而且寫了 BeginUpdate 和 EndUpdate 讓畫面載入大檔案時不會卡頓。

小視窗與安全機制：做好了「關於」小視窗顯示專案資訊，並且寫了「關閉確認」功能，使用者按關閉時會跳出對話框問「確定要離開嗎？」。
<img width="886" height="574" alt="image" src="https://github.com/user-attachments/assets/6a84c442-9b9d-4712-b2ae-90d7366cad11" />
