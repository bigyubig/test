# Project Glass Heart (MVP)

一個節奏跑酷遊戲原型，具有動態音樂系統和視覺反饋。

## 特色功能

- 🎵 **動態音樂系統**: 根據 Combo 數自動調整背景音樂清晰度
- 📹 **鏡頭震動**: 擊碎玻璃時產生打擊感
- 🔥 **Fever Mode**: 高 Combo 時背景顏色變化
- ✨ **粒子特效**: 擊碎玻璃的視覺反饋
- 🎮 **簡單操作**: 空白鍵或滑鼠左鍵即可遊玩

## 快速開始

1. 使用 Unity 2021.3 LTS 或更高版本開啟此專案
2. 閱讀 [README_SETUP.md](README_SETUP.md) 獲取完整的場景配置指南
3. 按照步驟設定場景並執行

## 專案結構

```
Assets/
└── Scripts/
    ├── CameraController.cs    # 鏡頭跟隨與震動
    ├── GameManager.cs         # 全局狀態管理
    └── GlassBreaker.cs        # 主角控制器
```

## 開發需求

- Unity 2021.3 LTS 或更高版本
- URP (Universal Render Pipeline) 推薦
- 音效與音樂資源（需自行準備）

## 詳細文檔

請參閱 [README_SETUP.md](README_SETUP.md) 獲取：
- 完整的 Unity 場景配置步驟
- Layer 和組件設定說明
- 常見問題排除
- 進階優化建議

## 授權

本專案採用 MIT License，詳見 [LICENSE](LICENSE) 文件。
