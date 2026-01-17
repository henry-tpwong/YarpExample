# Course API - 課程信息管理API

## 概述

用於管理課程信息的RESTful API，具有高級網關集成和版本支持功能。

## 功能特性

### 1. 網關保護與InternalGatewayToken
- **僅網關訪問**：所有API端點要求請求通過API網關
- **令牌驗證**：驗證`X-Internal-Gateway-Token`標頭（值：`9801919d-b188-42ab-bb2d-7243aba370aa`）
- **健康檢查例外**：`/api/courses/healthcheck`端點免於網關令牌驗證
  - 可通過Postman/Bruno直接訪問或通過網關訪問
  - 用於負載均衡器健康監控和服務發現

### 2. 動態API版本支持
- **x-api-version標頭**：支持動態基於版本的響應
- **版本檢測**：自動從請求標頭檢測版本：
  - `x-api-version: v2` → 在響應中返回"v2 (new version)"
  - 任何其他值或無標頭 → 在響應中返回"(old version)"
- **實時版本切換**：相同端點根據請求標頭返回不同的版本標識符

### 3. 響應中的端口和版本信息
- **響應元數據**：每個API響應包含：
  - `Port`：處理請求的服務實例的端口號
  - `Version`：基於請求標頭的動態版本標識符
- **路由可追溯性**：幫助識別哪個服務實例處理了請求
- **網關集成**：網關可以使用版本標頭實現A/B測試或分階段推出

### 4. 多實例負載均衡
- **輪詢負載均衡**：配置用於高可用性和可擴展性
- **雙實例支持**：默認在端口7001和7002上運行
- **健康檢查集成**：每個實例提供負載均衡器監控的健康狀態
- **主動健康檢查**：網關定期檢查實例健康狀態（每10秒）

### 5. 增強的錯誤處理
- **結構化錯誤響應**：所有端點的統一錯誤格式
- **網關兼容錯誤**：格式化的錯誤，便於網關正確處理
- **HTTP狀態碼**：針對不同場景的適當狀態碼

### 6. 全面的課程管理

#### 核心課程操作：
```
GET    /api/courses                    - 獲取所有課程（帶有5秒延遲用於負載測試）
GET    /api/courses/{id}               - 按ID獲取課程
GET    /api/courses/code/{code}        - 按代碼獲取課程
POST   /api/courses                    - 創建新課程
PUT    /api/courses/{id}               - 更新課程
DELETE /api/courses/{id}               - 刪除課程
```

#### 高級課程功能：
```
GET    /api/courses/department/{dept}  - 按院系獲取課程
GET    /api/courses/instructor/{name}  - 按講師獲取課程
GET    /api/courses/active             - 僅獲取活躍課程
GET    /api/courses/available          - 獲取有空位的課程
GET    /api/courses/search/{keyword}   - 按關鍵詞搜索課程
POST   /api/courses/{id}/enroll        - 為學生注冊課程
POST   /api/courses/{id}/drop          - 從課程中退選學生
```

#### 課程分析：
```
GET    /api/courses/stats/total        - 獲取課程統計總數
GET    /api/courses/stats/department   - 按院系獲取課程數量
GET    /api/courses/{id}/can-enroll    - 檢查課程是否可以接受注冊
```

### 7. 網關集成特性

#### 請求流程：
1. 客戶端 → API網關（端口7000）
2. 網關路由到Course API集群
3. 網關添加`X-Internal-Gateway-Token`標頭
4. Course API驗證網關令牌
5. Course API處理請求並返回帶有端口/版本信息的響應

#### 響應流程：
1. Course API → 網關（響應中包含端口）
2. 網關 → 客戶端
3. 客戶端可以查看哪個實例（端口）處理了請求

#### 網關配置：
- **路由**：`/gateway/api/courses/{**catch-all}`
- **集群**：具有輪詢負載均衡的`course-cluster`
- **目的地**：
  - `stable-destination`：http://localhost:7001
  - `canary-destination`：http://localhost:7002
- **健康檢查**：在`/api/courses/healthcheck`上進行主動健康檢查

### 8. 健康檢查系統
```
GET /api/courses/healthcheck
```
- 無需網關令牌
- 返回全面的健康信息：
  - 服務狀態
  - 服務名稱
  - 時間戳
  - 版本
  - 環境
- 網關用於：
  - 負載均衡器健康監控
  - 自動實例故障檢測
  - 服務發現

### 9. 配置

#### 應用程序設置：
- `CourseApi`：分頁、價格限制、貨幣的默認設置
- `InternalGatewayToken`：用於網關通信的安全令牌
- `Logging`：開發/生產環境的可配置日志級別

#### 端口配置：
- 實例1：端口7001（默認）
- 實例2：端口7002（默認）
- 可通過啟動配置文件配置

### 10. 運行服務

#### 啟動第一個實例（端口7001）：
```bash
dotnet run --launch-profile http-port-7001
```

#### 啟動第二個實例（端口7002）：
```bash
dotnet run --launch-profile http-port-7002
```

### 11. 測試

#### 直接訪問（僅健康檢查）：
```bash
curl -X GET http://localhost:7001/api/courses/healthcheck
```

#### 通過網關訪問：
```bash
# 通過網關的基本請求
curl -X GET http://localhost:7000/gateway/api/courses \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa"

# 帶版本標頭
curl -X GET http://localhost:7000/gateway/api/courses \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa" \
  -H "x-api-version: v2"
```

#### 版本測試：
```bash
# 舊版本（默認）
curl -X GET http://localhost:7001/api/courses/1 \
  -H "X-Internal-Gateway-Token: {token}"

# 新版本（v2）
curl -X GET http://localhost:7001/api/courses/1 \
  -H "X-Internal-Gateway-Token: {token}" \
  -H "x-api-version: v2"
```

### 12. 示例響應

#### 健康檢查響應：
```json
{
  "success": true,
  "message": "服務健康且正在運行",
  "data": {
    "status": "Healthy",
    "service": "Course API",
    "timestamp": "2023-12-20T09:34:23Z",
    "version": "1.0.0",
    "environment": "Development"
  },
  "version": "(old version)",
  "port": 7001
}
```

#### 課程響應（v2）：
```json
{
  "success": true,
  "message": "課程數據成功獲取",
  "data": {
    "id": 1,
    "code": "CS101",
    "name": "編程基礎",
    "description": "學習基本編程概念和C#語言",
    "credits": 3,
    "instructor": "王教授",
    "department": "計算機科學"
  },
  "version": "v2 (new version)",
  "port": 7002
}
```

### 13. 監控和調試

#### 關鍵響應字段：
- `port`：標識哪個實例（7001或7002）處理了請求
- `version`：顯示檢測到的API版本（基於標頭的舊/新版本）
- 成功/失敗指示器，便於監控

#### 網關路由驗證：
1. 檢查響應`port`字段以查看哪個實例處理了請求
2. 多個請求應顯示不同的端口（輪詢負載均衡）
3. 版本標頭更改應反映在響應`version`字段中

### 14. 業務規則和驗證

#### 課程注冊：
- 最大學生容量執行
- 防止重覆注冊
- 先決條件驗證
- 活躍課程狀態檢查

#### 課程管理：
- 唯一課程代碼執行
- 日期驗證（開始日期在結束日期之前）
- 價格範圍驗證（0-100,000）
- 學分範圍驗證（1-10學分）

### 15. 示例數據

API預加載了用於測試的示例課程：
- CS101：編程基礎（計算機科學）
- CS201：數據結構和算法（計算機科學）
- AI301：機器學習基礎（人工智能）
- SE401：軟件工程（軟件工程）
- DB301：數據庫系統（信息管理）

---

**注意**：此服務設計用於網關集成。所有生產流量應通過API網關流動，以確保安全、負載均衡和版本管理。健康檢查是唯一可訪問的直接端點，用於監控目的。
