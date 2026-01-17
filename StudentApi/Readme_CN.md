# Student API - 學生信息管理API

## 概述

用於管理學生信息的RESTful API，具有高級網關集成功能，支持穩定版和金絲雀版雙版本部署。

## 功能特性

### 1. 穩定版和金絲雀版支持
- **雙版本部署**：同時支持穩定版和金絲雀版本運行
- **版本配置**：使用獨立的配置文件：
  - `appsettings.stable.json` - 穩定版配置
  - `appsettings.canary.json` - 金絲雀版配置
- **版本標識**：每個版本在響應中用"stable version"或"canary version"標識自己

### 2. 網關保護與InternalGatewayToken
- **僅網關訪問**：所有API端點要求請求通過API網關
- **令牌驗證**：驗證`X-Internal-Gateway-Token`標頭（值：`9801919d-b188-42ab-bb2d-7243aba370aa`）
- **健康檢查例外**：`/api/students/healthcheck`端點免於網關令牌驗證
  - 可通過Postman/Bruno直接訪問或通過網關訪問
  - 用於健康監控和負載均衡

### 3. API版本標頭支持
- **x-api-version標頭**：支持通過網關進行基於版本的路由
- **版本響應**：API在所有響應中包含版本信息
- **網關集成**：當提供`x-api-version: v2`標頭時，網關路由到適當的版本

### 4. 響應中的端口和版本信息
- **響應元數據**：每個API響應包含：
  - `Port`：處理請求的服務實例的端口號
  - `Version`：來自配置的服務版本（穩定版/金絲雀版）
- **路由可追溯性**：幫助識別哪個服務實例（端口）和版本響應了請求
- **調試輔助**：有助於驗證網關路由決策

### 5. 增強的錯誤處理
- **結構化錯誤響應**：所有端點的統一錯誤格式
- **環境感知詳情**：開發環境返回堆棧跟蹤；生產環境提供通用消息
- **HTTP狀態碼**：針對不同錯誤類型的適當狀態碼：
  - 400：錯誤的請求（驗證錯誤）
  - 401：未經授權
  - 403：禁止訪問（網關令牌缺失/無效）
  - 404：未找到
  - 409：沖突（業務規則違規）
  - 500：內部服務器錯誤

### 6. API端點

#### 健康檢查
```
GET /api/students/healthcheck
```
- 無需網關令牌
- 返回服務健康狀態
- 用於負載均衡器健康檢查

#### 學生管理
```
GET    /api/students                    - 獲取所有學生
GET    /api/students/{id}               - 按ID獲取學生
POST   /api/students                    - 創建新學生
PUT    /api/students/{id}               - 更新學生
DELETE /api/students/{id}               - 刪除學生
GET    /api/students/by-major/{major}   - 按專業獲取學生
GET    /api/students/top/{minGPA}       - 按GPA獲取頂尖學生
POST   /api/students/{id}/courses       - 為學生添加課程
```

### 7. 網關集成特性

#### 請求流程：
1. 客戶端 → API網關（帶認證）
2. 網關添加`X-Internal-Gateway-Token`標頭
3. 網關基於以下條件路由：
   - `X-Canary: true`標頭用於金絲雀路由
   - `x-api-version`標頭用於基於版本的路由
   - 負載均衡策略
4. Student API驗證網關令牌
5. Student API處理請求並返回帶有端口/版本信息的響應

#### 響應流程：
1. Student API → 網關（響應中包含端口/版本）
2. 網關 → 客戶端
3. 客戶端可以查看哪個服務實例處理了請求

### 8. 配置

#### 應用程序設置：
- `ApiSettings`：學生年齡限制，默認頁面大小
- `InternalGatewayToken`：用於網關通信的安全令牌
- `version-control`：標識服務版本（穩定版/金絲雀版）

#### 端口配置：
- 穩定版：端口7003（默認）
- 金絲雀版：端口7004（默認）
- 可通過啟動配置文件配置

### 9. 運行服務

#### 啟動穩定版：
```bash
dotnet run --launch-profile http-7003-stable-version
```

#### 啟動金絲雀版：
```bash
dotnet run --launch-profile http-7004-canary-version
```

### 10. 測試

#### 直接訪問（僅健康檢查）：
```bash
curl -X GET http://localhost:7003/api/students/healthcheck
```

#### 通過網關訪問：
```bash
# 帶JWT認證和網關令牌
curl -X GET http://localhost:7000/gateway/api/students \
  -H "Authorization: Bearer {jwt-token}" \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa"
```

#### 版本特定請求：
```bash
# 請求v2 API版本
curl -X GET http://localhost:7000/gateway/api/students \
  -H "Authorization: Bearer {jwt-token}" \
  -H "x-api-version: v2"
```

### 11. 示例響應
```json
{
  "success": true,
  "message": "學生數據成功獲取",
  "data": [...],
  "version": "stable version",
  "port": 7003,
  "count": 5
}
```

### 12. 監控和調試

#### 檢查的響應標頭：
- `X-Response-Port`：響應服務的端口
- `X-Api-Version`：服務版本（穩定版/金絲雀版）
- 響應體包含JSON結構中的版本和端口

#### 網關路由驗證：
1. 檢查響應`port`字段以查看哪個實例處理了請求
2. 檢查`version`字段以查看穩定版/金絲雀版
3. 與網關路由規則比較以驗證正確的路由

---

**注意**：此服務設計為與API網關一起工作，不應直接訪問（健康檢查除外）。所有生產流量應通過網關流動，以確保安全、負載均衡和版本管理。
