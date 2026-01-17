# API 網關 - 基於 YARP 的微服務網關

## 概述

本 API 網關使用 **YARP (Yet Another Reverse Proxy)** 為 .NET 8.0 構建，作為一個強大的微服務網關，提供高級路由、安全、監控和流量管理能力。網關在整個代碼庫中支持英文和中文文檔。

## 快速開始

### 1. **啟動所有服務**
使用提供的批處理腳本一鍵啟動所有服務：
```bash
# Windows
services-start-all.bat

# 或者手動啟動每個服務：
# 網關（端口 7000）：cd ApiGateway && dotnet run --launch-profile http
# Course API（端口 7001）：cd CourseApi && dotnet run --launch-profile http-port-7001
# Course API（端口 7002）：cd CourseApi && dotnet run --launch-profile http-port-7002
# Student API 穩定版（端口 7003）：cd StudentApi && dotnet run --launch-profile http-7003-stable-version
# Student API 金絲雀版（端口 7004）：cd StudentApi && dotnet run --launch-profile http-7004-canary-version
```

### 2. **測試網關**
所有服務運行後，測試網關端點：
```bash
# 通過網關測試 Student API（80% 到穩定版，20% 到金絲雀版）
curl http://localhost:7000/gateway/api/students

# 通過網關測試 Course API（輪詢負載均衡）
curl http://localhost:7000/gateway/api/courses

# 使用金絲雀頭測試（路由到金絲雀版本）
curl -H "X-Canary: true" http://localhost:7000/gateway/api/students
```

## 核心功能

### 1. **使用 YARP 的反向代理**
- 從 `appsettings.json` 動態路由配置
- 基於路徑的路由，支持通配符 (`/{**catch-all}`)
- 請求/響應轉換管道
- 自定義 HTTP 客戶端工廠，用於細粒度控制

### 2. **JWT 認證與授權**
- JWT Bearer 令牌驗證
- 可配置的簽發者、受眾和簽名密鑰
- 支持 HMAC-SHA256 (HS256) 對稱加密
- 可自定義的驗證選項（簽發者、受眾、生命周期、簽名密鑰）
- 可配置的時鐘偏差容忍度

### 3. **使用 OpenTelemetry 的分布式追蹤**
- 與 OpenTelemetry 集成，用於分布式追蹤
- ASP.NET Core 和 HTTP 客戶端插裝
- OTLP（OpenTelemetry 協議）導出器支持
- 服務名稱標識 (`yarpProxy`)

### 4. **輸出緩存**
- 可自定義策略的響應緩存
- 基於查詢字符串、標頭（Authorization、x-api-version、X-Canary）的緩存變化
- Student API 緩存 30 秒過期時間
- 緩存標記，用於目標失效

### 5. **速率限制**
- 固定窗口速率限制（12 秒內 4 個請求）
- 可配置的隊列容量（2 個請求）
- FIFO（先進先出）隊列處理
- 超出限制時返回 HTTP 503 響應
- 基於 IP 的客戶端區分

### 6. **負載均衡策略**
- **Student API 的加權負載均衡（80%/20% 流量分配）**：
  - **student-stable-route**：80% 流量路由到穩定版本（`localhost:7003`）- 默認路由（優先級 2）
  - **student-canary-route**：20% 流量路由到金絲雀版本（`localhost:7004`）- 需要 `X-Canary: true` 標頭（優先級 1）
  - **測試方法**：兩個不同優先級的路由測試金絲雀部署的 80% vs 20% 流量分布
  - **基於標頭的路由**：使用 `X-Canary: true` 標頭顯式路由到金絲雀版本
- **Course API 的輪詢負載均衡**：
  - **courseRoute**：在兩個目的地（`localhost:7001`、`localhost:7002`）之間簡單的輪詢負載均衡
  - 無權重分配 - 穩定版和金絲雀版之間均等分布
- 可配置的會話親和性（粘性會話）
- 與 ConsecutiveFailures 策略集成的健康檢查

### 7. **金絲雀部署支持**
- 自定義 `CanaryMiddleware` 用於部署路由
- 基於標頭的金絲雀檢測（`X-Canary`）
- 基於優先級的路由（首先檢查金絲雀路由）
- 優雅回退到穩定版本

### 8. **健康監控**
- 所有集群的主動健康檢查
- 可配置的間隔（10 秒）和超時時間
- 連續失敗閾值（3 次失敗）
- 自動標記目的地為不健康/健康

### 9. **請求/響應轉換**
- 路徑前綴移除（`/gateway`）
- **`X-Internal-Gateway-Token`**：注入所有請求的安全令牌，防止直接調用後端服務。後端服務驗證此令牌以確保請求通過網關。
- X-Forwarded 標頭，用於代理鏈追蹤
- 請求標頭覆制控制
- 自定義轉換提供程序，用於擴展性

### 10. **安全特性**
- TLS 協議配置（TLS 1.1、1.2、1.3）
- 可配置的每個服務器最大連接數（10）
- 僅開發環境的證書驗證繞過
- 請求活動超時（90 秒）
- CORS 策略配置

### 11. **會話親和性（粘性會話）**
- HashCookie 策略，用於會話持久性
- HTTPS 環境的安全、HttpOnly cookie
- 可配置的親和性鍵名
- 失敗策略，用於重新分配

## 架構

### 項目結構
```
ApiGateway/
├── Extensions/           # 服務集合擴展
├── Filters/             # 自定義過濾器和中間件
├── HttpClientFactory/   # 自定義 HTTP 客戶端工廠
├── LoadBalance/         # 負載均衡中間件
├── Models/Configs/      # 配置模型
└── Program.cs           # 主應用程序入口點
```

### 配置文件
- `appsettings.json` - 帶有詳細雙語注釋的主配置
- `Program.cs` - 帶有全面配置的應用程序設置

## 配置詳情

### JWT 配置
```json
"Jwt": {
  "Issuer": "https://auth.mycorp.local",
  "Audience": "api://mycorp-gateway",
  "SigningKey": "5aE9jL7qX2uV8wR3yT0pN6sC4dB1kF9zG8hD2mQ",
  "ValidateIssuer": true,
  "ValidateAudience": true,
  "ValidateLifetime": true,
  "ValidateIssuerSigningKey": true,
  "ClockSkewSeconds": 300
}
```

### 反向代理路由
1. **student-canary-route**（優先級：1）
   - 路徑：`/gateway/api/students/{**catch-all}`
   - 需要 `X-Canary: true` 標頭
   - 路由到：`student-canary-cluster`（localhost:7004）

2. **student-stable-route**（優先級：2）
   - 路徑：`/gateway/api/students/{**catch-all}`
   - 默認路由（無標頭要求）
   - 路由到：`student-stable-cluster`（localhost:7003）

3. **courseRoute**
   - 路徑：`/gateway/api/courses/{**catch-all}`
   - 路由到：`course-cluster`（localhost:7001、localhost:7002）
   - 輪詢負載均衡

### 集群配置
- **student-stable-cluster**：單一目的地（localhost:7003）
- **student-canary-cluster**：單一目的地（localhost:7004）
- **course-cluster**：多個目的地，使用輪詢負載均衡
  - 穩定版：localhost:7001
  - 金絲雀版：localhost:7002

## 使用示例

### 啟動網關
```bash
dotnet run --launch-profile https
```

### API 端點
```
# Student API（通過網關）
GET http://localhost:7000/gateway/api/students
GET http://localhost:7000/gateway/api/students/123

# Course API（通過網關）
GET http://localhost:7000/gateway/api/courses
POST http://localhost:7000/gateway/api/courses

# 使用金絲雀標頭
GET http://localhost:7000/gateway/api/students
X-Canary: true
```

### 健康檢查
```
# Student API 健康檢查
GET http://localhost:7003/api/students/healthcheck

# Course API 健康檢查
GET http://localhost:7001/api/courses/healthcheck
```

## 開發特性

### 雙語文檔
- 所有代碼注釋提供英文和中文版本
- 配置文件包含詳細的解釋性注釋
- 教學導向的文檔，解釋"為什麽"而不僅僅是"是什麽"

### 調試標頭
訪問調試端點以檢查標頭：
```
GET http://localhost:7000/gateway/api/students/debug/headers
```

### 自定義轉換
轉換添加的示例自定義標頭：
- `x-custom-transform-request-header`
- `x-custom-transform-response-header`
- `x-current-timestamp`（來自 CustomTransformProvider）

## 性能考慮

### 連接管理
- 每個目標服務器的最大 10 個連接
- 啟用 HTTP/2 多連接
- 90 秒連接超時
- 無自動重定向或解壓縮

### 緩存策略
- Student API 響應緩存 30 秒
- 緩存根據 Authorization 標頭和 API 版本變化
- 金絲雀版與穩定版的單獨緩存

### 速率限制
- 保護網關免受過量流量影響
- 防止後端服務過載
- 可配置的窗口和隊列限制

## 安全注意事項

### 生產環境考慮
1. **JWT 簽名密鑰**：存儲在 UserSecrets/環境變量/KeyVault 中
2. **證書驗證**：在生產環境中禁用 `DangerousAcceptAnyServerCertificate`
3. **TLS 協議**：優先使用 TLS 1.2/1.3，而非已棄用的 TLS 1.1
4. **標頭**：確保正確的 X-Forwarded 標頭用於安全審計

### 開發環境設置
- 接受自簽名證書
- 啟用調試級別日志記錄
- 開發環境提供詳細的錯誤消息

## 監控和可觀測性

### OpenTelemetry 集成
- 追蹤通過網關的請求
- 檢測傳入和傳出的 HTTP 調用
- 導出到兼容 OTLP 的收集器

### 健康監控
- 每 10 秒主動健康檢查
- 3 次連續失敗將目的地標記為不健康
- 首次成功響應時自動恢覆

### 日志記錄
- YARP 特定的調試日志記錄
- Microsoft 和托管生命周期調試信息
- 網關操作詳情

## 擴展性

### 自定義過濾器
- `VersionBasedRoutingFilter`：驗證路由配置
- `CustomTransformProvider`：添加自定義請求轉換
- `CanaryMiddleware`：實現金絲雀部署邏輯

### 擴展點
1. **ServiceCollectionExtensions**：添加自定義認證方案
2. **TransformBuilderExtensions**：創建自定義請求/響應轉換
3. **自定義 HTTP 客戶端工廠**：修改 HTTP 客戶端行為

## 部署場景

### 金絲雀部署
1. 將新版本部署到金絲雀集群
2. 使用 `X-Canary: true` 標頭路由 20% 流量
3. 監控指標和錯誤率
4. 逐漸增加流量或回滾

### 藍綠部署
1. 使用不同的端口集群（7001/7002、7003/7004）
2. 在路由器級別切換流量
3. 即時回滾能力

### 會話親和性
- 為有狀態應用程序啟用
- 使用 HashCookie 策略以提高性能
- 配置失敗重新分配策略

## 故障排除

### 常見問題
1. **PathRemovePrefix 錯誤**：確保路徑以 `/` 開頭
2. **JWT 驗證失敗**：檢查簽發者、受眾和簽名密鑰
3. **速率限制 503 錯誤**：調整 `PermitLimit` 和 `QueueLimit`
4. **健康檢查失敗**：驗證後端服務可用性

### 調試工具
- 使用調試標頭端點
- 檢查 OpenTelemetry 追蹤
- 監控網關日志
- 使用 `VersionBasedRoutingFilter` 驗證配置

## 依賴項

### NuGet 包
- `Yarp.ReverseProxy`（2.3.0）- 核心反向代理功能
- `Microsoft.AspNetCore.Authentication.JwtBearer`（8.0.22）- JWT 認證
- `OpenTelemetry` 套件（1.14.0）- 分布式追蹤
- `Swashbuckle.AspNetCore`（6.4.0）- API 文檔（如果啟用）

## 未來增強

### 計劃功能
1. **API 文檔**：Swagger/OpenAPI 集成
2. **指標導出**：Prometheus 指標端點
3. **配置 UI**：基於 Web 的配置管理
4. **插件系統**：動態過濾器/轉換加載
5. **多租戶**：租戶感知的路由和策略

### 可擴展性改進
1. **集群管理**：動態集群配置
2. **斷路器**：高級故障處理
3. **請求緩沖**：大負載支持
4. **WebSocket 支持**：實時通信

## 結論

此 API 網關為微服務架構提供了全面的解決方案，結合了 YARP 的強大功能與企業級的安全、監控和流量管理特性。雙語文檔確保英文和中文開發團隊都能訪問，而模塊化架構允許輕松擴展和自定義。

---

**注意**：本 README 基於 `Program.cs` 和 `appsettings.json` 中的配置。有關最新信息，請參考包含詳細雙語注釋解釋每個配置選項和實現細節的源代碼文件。
