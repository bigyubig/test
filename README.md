# Timer - 計時器

一個簡單易用的10分鐘計時器，提供Python命令列版本和網頁版本。

## 功能特點

- ⏱️ 預設10分鐘倒數計時
- 📊 進度條顯示
- ⏸️ 支持暫停/繼續
- 🔔 計時完成提醒
- 🎨 美觀的使用界面

## 使用方法

### Python 版本

1. **運行預設10分鐘計時器:**
   ```bash
   python3 timer.py
   ```

2. **自訂計時時間（例如：5分鐘）:**
   ```bash
   python3 timer.py 5
   ```

3. **停止計時器:**
   按 `Ctrl+C`

### 網頁版本

直接在瀏覽器中打開 `timer.html` 文件即可使用：

```bash
# 在瀏覽器中打開
open timer.html  # macOS
xdg-open timer.html  # Linux
start timer.html  # Windows
```

或者直接雙擊 `timer.html` 文件。

## 功能說明

### Python 版本特點:
- 終端機內運行
- 實時顯示剩餘時間和進度條
- 完成時發出提示音
- 支持鍵盤中斷（Ctrl+C）

### 網頁版本特點:
- 美觀的圖形界面
- 可自訂分鐘數
- 支持暫停/繼續功能
- 瀏覽器通知提醒
- 響應式設計，支持移動裝置

## 系統需求

- **Python 版本**: Python 3.6+
- **網頁版本**: 現代瀏覽器（Chrome, Firefox, Safari, Edge）

## License

MIT License
