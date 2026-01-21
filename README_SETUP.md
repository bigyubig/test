# Project Glass Heart (MVP) - Unity 設定指南

## 📋 專案概述

這是一個節奏跑酷遊戲的 MVP 原型，玩家控制角色自動向前奔跑，並在正確時機擊碎玻璃障礙物。遊戲具有以下特色：

- **動態音樂系統**: 根據 Combo 數調整背景音樂的清晰度（Low Pass Filter）
- **鏡頭震動**: 擊碎玻璃時產生打擊感
- **Fever Mode**: 高 Combo 時背景顏色變化，進入狂熱模式
- **粒子特效與音效**: 擊碎玻璃時的視覺與聽覺反饋

---

## 🛠️ 核心依賴

- **Unity 版本**: 2021.3 LTS 或更高版本推薦
- **渲染管線**: URP (Universal Render Pipeline) 推薦，Built-in 也可用
- **必要組件**: `AudioLowPassFilter`

---

## 📂 專案結構

```
Project Glass Heart/
├── Assets/
│   └── Scripts/
│       ├── CameraController.cs    (鏡頭跟隨與震動效果)
│       ├── GameManager.cs         (全局狀態、音樂、視覺控制)
│       └── GlassBreaker.cs        (主角控制器)
└── README_SETUP.md                (本文件)
```

---

## 🚀 Unity 場景配置步驟

### 步驟 1: 建立新場景

1. 在 Unity 中，點擊 **File > New Scene**
2. 選擇 **3D (Built-in)** 或 **3D (URP)** 模板
3. 儲存場景為 `MainScene`

---

### 步驟 2: 設定 Layer

1. 點擊 Unity 右上角的 **Layer 下拉選單**
2. 選擇 **Edit Layers...**
3. 在 **User Layer 6**（或任何空白 Layer）中輸入：`Glass`

> **⚠️ 重要**: 沒有設定 Layer，主角將無法偵測到玻璃障礙物！

---

### 步驟 3: 建立主角 (Player)

1. 在 **Hierarchy** 中，右鍵點擊 > **3D Object > Cube**（或 Sphere）
2. 命名為 `Player`
3. 設定 **Transform**:
   - Position: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

#### 新增組件到 Player

1. **新增 GlassBreaker 腳本**:
   - 選擇 `Player` 物件
   - 點擊 **Add Component**
   - 搜尋並選擇 `GlassBreaker`

2. **設定 GlassBreaker 參數**:
   - **Move Speed**: `10`
   - **Break Radius**: `3.5`
   - **Glass Layer**: 勾選 `Glass` Layer
   - **Shatter Effect Prefab**: 拖入粒子特效 Prefab（稍後製作）
   - **Break Sound Clip**: 拖入玻璃碎裂音效（需自行準備）
   - **Sfx Volume**: `1.0`

3. **新增 Trail Renderer**（可選）:
   - 點擊 **Add Component** > **Trail Renderer**
   - 調整 **Time**: `0.5`
   - 調整 **Width**: 從 `1` 到 `0.1`
   - 設定 **Material**: 選擇一個發光材質

---

### 步驟 4: 設定攝影機 (Main Camera)

1. 選擇 **Hierarchy** 中的 `Main Camera`

2. **新增 CameraController 腳本**:
   - 點擊 **Add Component** > `CameraController`
   - **Player Target**: 拖入 `Player` 物件
   - **Smooth Speed**: `0.125`

3. **新增 GameManager 腳本**:
   - 點擊 **Add Component** > `GameManager`
   - **Main Cam**: 拖入 `Main Camera` 自己
   - **Normal Color**: `RGB(0.1, 0.1, 0.1)` 深灰色
   - **Fever Color**: `RGB(0.3, 0.0, 0.0)` 暗紅色

4. **新增 Audio Source**:
   - 點擊 **Add Component** > **Audio Source**
   - **AudioClip**: 拖入背景音樂（需自行準備 BGM）
   - **勾選 Loop**
   - **勾選 Play On Awake**
   - **Volume**: `0.5`

5. **新增 Audio Low Pass Filter**:
   - 點擊 **Add Component** > **Audio Low Pass Filter**
   - **Cutoff Frequency**: 隨意設定（腳本會自動控制）

6. **回頭設定 GameManager**:
   - 選擇 `Main Camera`
   - 找到 **GameManager** 組件
   - **Bgm Filter**: 拖入 `Main Camera` 上的 **Audio Low Pass Filter** 組件
   - **Smooth Time**: `2`

7. **調整攝影機位置**:
   - **Position**: `(-5, 2, -10)` （在玩家後方且稍微上方）
   - **Rotation**: `(0, 0, 0)`

---

### 步驟 5: 建立玻璃障礙物 (Glass Walls)

1. **建立第一個玻璃牆**:
   - 右鍵點擊 **Hierarchy** > **3D Object > Cube**
   - 命名為 `GlassWall`
   - 設定 **Transform**:
     - Position: `(10, 0, 0)`
     - Scale: `(0.5, 5, 5)` （薄牆狀）

2. **⚠️ 關鍵步驟 - 設定 Layer**:
   - 選擇 `GlassWall` 物件
   - 在 **Inspector** 右上角的 **Layer 下拉選單** 中選擇 `Glass`

3. **新增 Collider**（通常 Cube 會自動附帶 Box Collider）:
   - 確保有 **Box Collider** 組件存在

4. **設定材質**（可選，增加視覺效果）:
   - 建立一個新材質：**Assets > Create > Material**
   - 命名為 `GlassMaterial`
   - 設定 **Rendering Mode**: `Transparent`
   - 調整 **Albedo** 顏色與透明度（例如淡藍色，Alpha = 0.5）
   - 拖曳材質到 `GlassWall` 上

5. **複製多個玻璃牆**:
   - 選擇 `GlassWall`
   - 按 **Ctrl+D** 複製
   - 調整新牆壁的 **Position X**，例如 `20, 30, 40...`
   - 建議每隔 5-10 單位放置一個

---

### 步驟 6: 建立粒子特效 (Shatter Effect)

1. **建立粒子系統**:
   - 右鍵點擊 **Hierarchy** > **Effects > Particle System**
   - 命名為 `ShatterEffect`

2. **基本設定**:
   - **Duration**: `0.5`
   - **Looping**: **取消勾選**
   - **Start Lifetime**: `0.5`
   - **Start Speed**: `5`
   - **Start Size**: `0.1` 到 `0.3`
   - **Start Color**: 白色或淡藍色

3. **Emission 設定**:
   - **Rate over Time**: `0`
   - 勾選 **Bursts**
   - 新增 Burst: **Time = 0**, **Count = 30**

4. **Shape 設定**:
   - **Shape**: `Sphere`
   - **Radius**: `1`

5. **儲存為 Prefab**:
   - 將 `ShatterEffect` 從 **Hierarchy** 拖曳到 **Project** 視窗的 **Assets** 資料夾
   - 刪除 Hierarchy 中的 `ShatterEffect`（Prefab 已儲存）

6. **套用到 Player**:
   - 選擇 `Player` 物件
   - 在 **GlassBreaker** 組件中，將 **Shatter Effect Prefab** 欄位拖入剛才儲存的 Prefab

---

### 步驟 7: 準備音效與音樂

1. **背景音樂 (BGM)**:
   - 準備一首 `.mp3` 或 `.wav` 格式的音樂
   - 拖入 **Project** 視窗的 **Assets** 資料夾
   - 套用到 `Main Camera` 的 **Audio Source** 組件

2. **玻璃碎裂音效**:
   - 準備一個玻璃碎裂音效檔案
   - 拖入 **Assets** 資料夾
   - 套用到 `Player` 的 **GlassBreaker > Break Sound Clip**

> **提示**: 可以從免費資源網站下載，例如 [Freesound.org](https://freesound.org/)

---

## ▶️ 執行與測試

1. **按下 Unity 上方的 Play 按鈕 (▶)**

2. **預期行為**:
   - 主角自動向右移動
   - 背景音樂播放，但聲音悶悶的（Low Pass Filter 作用中）
   - 畫面背景為深灰色

3. **操作測試**:
   - 當主角接近玻璃牆時，按下 **Space** 鍵或 **滑鼠左鍵**
   - **預期結果**:
     - 玻璃牆消失
     - 粒子特效爆發
     - 播放碎裂音效
     - 鏡頭震動
     - Combo 數增加

4. **連續擊碎測試**:
   - 連續擊碎 5 個玻璃後，音樂應該變得更清晰
   - 連續擊碎 20 個後：
     - 音樂完全清晰（Fever Mode）
     - 背景顏色逐漸變為暗紅色

---

## 🐛 常見問題排除

### 問題 1: 按下 Space 沒有反應

**解決方法**:
- 確認 `GlassWall` 的 **Layer** 設定為 `Glass`
- 確認 `Player` 的 **GlassBreaker > Glass Layer** 有勾選 `Glass`
- 確認 `GlassWall` 有 **Collider** 組件
- 確認 **Break Radius** 夠大（建議 3.5 或更大）

### 問題 2: 音樂沒有變化

**解決方法**:
- 確認 `Main Camera` 有 **Audio Low Pass Filter** 組件
- 確認 **GameManager > Bgm Filter** 有正確拖入 Filter 組件
- 確認 **Audio Source** 的音樂有播放

### 問題 3: 鏡頭不跟隨主角

**解決方法**:
- 確認 **CameraController > Player Target** 有拖入 `Player` 物件
- 確認攝影機的初始位置在玩家後方

### 問題 4: 粒子特效沒有出現

**解決方法**:
- 確認 **GlassBreaker > Shatter Effect Prefab** 有拖入 Prefab
- 確認 Prefab 中的 Particle System 設定正確

---

## 🎨 進階優化建議

1. **視覺效果**:
   - 為玻璃牆新增 **Emission** 材質，讓它發光
   - 新增 **Post Processing** 效果（Bloom, Color Grading）

2. **音效設計**:
   - 準備多個不同音高的碎裂音效，隨機播放
   - 新增 Combo 達成時的特殊音效

3. **遊戲性**:
   - 新增 **分數系統** 顯示在螢幕上（使用 UI Text）
   - 新增 **Miss 判定**：如果太早或太晚按，Combo 歸零
   - 新增 **節奏提示**：玻璃牆閃爍提示正確時機

4. **關卡設計**:
   - 將玻璃牆位置與 BGM 節拍同步
   - 新增不同高度的障礙物
   - 新增移動的障礙物

---

## 📚 腳本說明

### CameraController.cs
- **功能**: 鏡頭平滑跟隨主角，提供震動效果
- **關鍵方法**: `Shake(duration, magnitude)` - 觸發鏡頭震動

### GameManager.cs
- **功能**: 全局狀態管理、動態音樂、視覺效果
- **關鍵變數**: `currentCombo` - 當前連擊數
- **關鍵方法**: `AddCombo()` - 增加 Combo

### GlassBreaker.cs
- **功能**: 主角控制器、碰撞偵測、反饋系統
- **關鍵方法**:
  - `AttemptBreak()` - 偵測並擊碎玻璃
  - `BreakObject(GameObject target)` - 執行擊碎邏輯

---

## 📝 檢查清單

在執行遊戲前，請確認：

- [ ] 已建立 `Glass` Layer
- [ ] `GlassWall` 的 Layer 設定為 `Glass`
- [ ] `Player` 上掛載了 `GlassBreaker` 腳本
- [ ] `Main Camera` 上掛載了 `CameraController` 和 `GameManager` 腳本
- [ ] `Main Camera` 有 `Audio Source` 和 `Audio Low Pass Filter`
- [ ] `GameManager` 的 `Bgm Filter` 欄位已設定
- [ ] `GlassBreaker` 的 `Glass Layer` 有勾選 `Glass`
- [ ] 已建立並套用 `ShatterEffect` Prefab
- [ ] 已準備音樂和音效檔案

---

## 🎯 完成！

如果以上步驟都正確完成，你應該能夠體驗到：
- ✅ 流暢的自動跑酷
- ✅ 打擊感十足的玻璃碎裂
- ✅ 動態變化的音樂沉浸感
- ✅ Fever Mode 的視覺衝擊

現在開始製作你的關卡，調整節奏，打造獨特的音樂跑酷體驗吧！

---

## 📞 支援

如果遇到問題，請檢查：
1. Unity 控制台 (Console) 是否有錯誤訊息
2. 所有 Inspector 欄位是否都已正確設定
3. Layer 和 Collider 設定是否正確

祝開發順利！🎮
