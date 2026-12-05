# gas-station-simulator — 加油站模擬系統（C# Windows Forms）

> 以 C# Windows Forms 製作的加油機模擬程式：選擇 92、95 無鉛汽油或超級柴油後，可用「加滿」模式指定公升數，或用「隨機」模式模擬實際加油，以計時器每 0.1 秒累加油量與金額，並可按停止按鈕先減速再停止。

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6)
![License](https://img.shields.io/badge/license-MIT-blue)

本專案為程式設計課程期末專案，練習多視窗切換、事件驅動程式設計與 `Timer` 元件的使用。

| 視窗 | 標題 | 功能 |
|---|---|---|
| Form1 | 加油站 | 歡迎畫面 |
| Form2 | 油表 | 選擇油品（92／95／柴油） |
| Form6 | 92 無鉛汽油 | 每公升 29.2 元 |
| Form4 | 95 無鉛汽油 | 每公升 30.8 元 |
| Form5 | 超級柴油 | 每公升 26.8 元 |

---

## 核心特點與技術亮點

- **兩種加油模式**：「加滿」依輸入公升數加到目標即停止；「隨機」不設上限，持續加油直到使用者按停止，兩個核取方塊互斥切換。
- **計時器動畫**：`Timer` 每 100 毫秒觸發一次，油量加 0.1 公升並即時更新公升數與金額（`ToString("C")` 貨幣格式）。
- **兩段式停止**：隨機模式下第一次按停止會把計時器間隔加倍、模擬油槍減速，第二次才完全停止。
- **金額精確計算**：油量與金額使用 `decimal` 型別，避免浮點數累加誤差；加滿模式以「公升 × 單價」重新計算，不累積誤差。
- **輸入驗證**：公升數與油價須為大於 0 的數值，否則以 `MessageBox` 提示。

## 系統架構與技術棧

| 項目 | 內容 |
|---|---|
| 程式語言 | C# |
| 框架 | .NET Framework 4.7.2、Windows Forms |
| 開發工具 | Visual Studio |
| 主要元件 | `Timer`、`CheckBox`、`TextBox`、`Label`、`Button` |

```mermaid
flowchart LR
    A[Form1 歡迎畫面] --> B[Form2 選擇油品]
    B -->|92| C[Form6]
    B -->|95| D[Form4]
    B -->|柴油| E[Form5]
    C & D & E --> F{模式}
    F -->|加滿| G[加到指定公升數自動停止]
    F -->|隨機| H[持續加油，停止鍵先減速再停止]
```

## 專案架構目錄

```
gas-station-simulator/
├── 期末專案.csproj          # Visual Studio 專案檔
├── Program.cs              # 進入點，啟動 Form1
├── App.config
├── Form1.cs / .Designer.cs / .resx   # 歡迎畫面
├── Form2.cs / .Designer.cs / .resx   # 油品選擇
├── Form3.cs / .Designer.cs / .resx   # 早期版本的加油畫面（整數公升）
├── Form4.cs / .Designer.cs / .resx   # 95 無鉛
├── Form5.cs / .Designer.cs / .resx   # 超級柴油
├── Form6.cs / .Designer.cs / .resx   # 92 無鉛
├── Properties/             # 組件資訊與資源
├── LICENSE
└── README.md
```

## 關鍵技術實作細節

### 1. 計時器驅動的加油過程

按下「加油」時重設油量與金額並啟動 `timerRefuel`。每次 `Tick`：加滿模式在未達目標時加 0.1 公升（超過時修正為目標值），達標即停止；隨機模式則無條件累加。

### 2. 停止按鈕的狀態機

以 `isStopping` 旗標記錄狀態：第一次按下時 `Interval *= 2` 並設定旗標，第二次按下才呼叫 `Stop()`。加滿模式下按停止會直接結束。

## 量化成果與效能表現

| 項目 | 數值 |
|---|---|
| 視窗 | 6 個 |
| 油品 | 3 種 |
| 更新頻率 | 每 100 毫秒 0.1 公升 |

## 快速開始

環境需求：Windows、Visual Studio 2019 以上（安裝「.NET 桌面開發」工作負載）。

```powershell
# 以 Visual Studio 開啟專案檔後按 F5 執行
start 期末專案.csproj
```

## 個人貢獻

本專案由本人獨立完成，包含介面設計與程式實作。

## 結果圖表

<!-- 將截圖放到 docs/ 資料夾後，取消下面的註解：
![選擇油品](docs/select.png)
![加油畫面](docs/refuel.png)
-->

## 授權

本專案採用 [MIT License](LICENSE)。Copyright (c) 2026 李基旗
