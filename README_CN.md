# YARP微服務網關示例項目

## 概述

這是一個基於 **YARP (Yet Another Reverse Proxy)** 構建的完整微服務網關示例項目，展示了現代微服務架構中的API網關、反向代理、負載均衡、金絲雀部署等核心概念。

### 🎯 項目目標
- 演示YARP在.NET 8.0中的實際應用
- 展示微服務網關的關鍵功能：路由、安全、監控、流量管理
- 提供可運行的完整示例，用於學習和測試
- 支持中英文雙語文檔，適合國際化團隊

## 🏗️ 項目架構

```
YarpExample/
├── ApiGateway/           # 基於YARP的API網關（核心組件）
├── StudentApi/          # 學生信息管理API服務
├── CourseApi/           # 課程信息管理API服務
├── Bruno/               # API測試集合（使用Bruno測試工具）
└── services-*.bat       # 服務管理腳本
```

### 架構圖
```
客戶端請求
    ↓
┌─────────────────────────────────────────┐
│           API Gateway (端口 7000)       │
│   - JWT認證與授權                       │
│   - 路由與負載均衡                     │
│   - 速率限制與緩存                     │
│   - 分布式追蹤                         │
└─────────────────┬───────────────────────┘
                  │
    ┌─────────────┼─────────────┐
    ↓             ↓             ↓
┌─────────┐ ┌─────────┐ ┌─────────┐
│Student  │ │Student  │ │Course   │
│Stable   │ │Canary   │ │API      │
│(7003)   │ │(7004)   │ │(7001/2) │
└─────────┘ └─────────┘ └─────────┘
```

## 🚀 快速開始

### 1. 前提條件
- .NET 8.0 SDK 或更高版本
- Windows/Linux/macOS 操作系統
- 推薦使用 Visual Studio Code 或 Visual Studio 2022

### 2. 一鍵啟動所有服務
```bash
# Windows
services-start-all.bat

# 或手動啟動（推薦開發時使用）：
# 網關：cd ApiGateway && dotnet run --launch-profile http
# Course API實例1：cd CourseApi && dotnet run --launch-profile http-port-7001
# Course API實例2：cd CourseApi && dotnet run --launch-profile http-port-7002
# Student API穩定版：cd StudentApi && dotnet run --launch-profile http-7003-stable-version
# Student API金絲雀版：cd StudentApi && dotnet run --launch-profile http-7004-canary-version
```

### 3. 驗證服務運行
```bash
# 檢查網關健康狀態
curl http://localhost:7000/gateway/api/students/healthcheck

# 測試Student API
curl http://localhost:7000/gateway/api/students

# 測試Course API
curl http://localhost:7000/gateway/api/courses

# 測試金絲雀版本
curl -H "X-Canary: true" http://localhost:7000/gateway/api/students
```

## 📦 子項目介紹

### 1. **ApiGateway** - 核心網關
基於YARP構建，提供以下功能：
- **動態路由配置**：從appsettings.json加載路由規則
- **JWT認證**：支持Bearer令牌驗證
- **負載均衡**：加權負載均衡（80%/20%）和輪詢負載均衡
- **速率限制**：固定窗口速率限制（4請求/12秒）
- **輸出緩存**：基於標頭的響應緩存
- **健康檢查**：主動監控後端服務健康狀態
- **分布式追蹤**：集成OpenTelemetry
- **金絲雀部署**：支持通過標頭路由到金絲雀版本

### 2. **StudentApi** - 學生API服務
RESTful API服務，特點：
- **雙版本部署**：穩定版（7003端口）和金絲雀版（7004端口）
- **網關保護**：使用`X-Internal-Gateway-Token`防止直接訪問
- **版本感知**：響應中包含服務版本和端口信息
- **健康檢查**：獨立的健康檢查端點，用於負載均衡

### 3. **CourseApi** - 課程API服務
RESTful API服務，特點：
- **多實例部署**：兩個實例（7001和7002端口）輪詢負載均衡
- **動態版本**：基於`x-api-version`標頭的版本切換
- **全面管理**：課程創建、查詢、注冊、退選等功能
- **業務驗證**：價格、學分、容量等業務規則驗證

## 🔧 關鍵配置

### 1. 路由配置
```json
{
  "student-canary-route": {
    "ClusterId": "student-canary-cluster",
    "Order": 1,  // 優先級高
    "Headers": [{ "Name": "X-Canary", "Values": ["true"] }]
  },
  "student-stable-route": {
    "ClusterId": "student-stable-cluster", 
    "Order": 2,  // 優先級低（默認路由）
  },
  "courseRoute": {
    "ClusterId": "course-cluster",
    "LoadBalancingPolicy": "RoundRobin"
  }
}
```

### 2. 負載均衡策略
- **Student API**：加權負載均衡（80%穩定版，20%金絲雀版）
- **Course API**：輪詢負載均衡（兩個實例平均分配）

### 3. 安全配置
- **JWT令牌**：用於客戶端認證
- **內部網關令牌**：`X-Internal-Gateway-Token`防止直接後端調用
- **速率限制**：保護網關和後端服務

## 🧪 測試與調試

### 1. 使用Bruno進行API測試
項目包含完整的Bruno測試集合：
```bash
# 在Bruno中導入Bruno/目錄下的測試集合
```

### 2. 調試端點
```
# 查看請求標頭（調試用）
GET http://localhost:7000/gateway/api/students/debug/headers

# 健康檢查端點
GET http://localhost:7003/api/students/healthcheck
GET http://localhost:7001/api/courses/healthcheck
```

### 3. 監控指標
- **OpenTelemetry追蹤**：通過Jaeger或Zipkin查看分布式追蹤
- **服務端口信息**：響應中包含處理請求的服務端口
- **版本信息**：響應中包含服務版本標識

## 📊 流量管理示例

### 1. 金絲雀部署測試
```bash
# 默認路由到穩定版（80%流量）
curl http://localhost:7000/gateway/api/students

# 明確路由到金絲雀版（20%流量）
curl -H "X-Canary: true" http://localhost:7000/gateway/api/students
```

### 2. API版本控制
```bash
# 舊版本API
curl http://localhost:7000/gateway/api/courses

# 新版本API（v2）
curl -H "x-api-version: v2" http://localhost:7000/gateway/api/courses
```

### 3. 負載均衡驗證
```bash
# 多次請求Course API，查看不同端口響應
for i in {1..5}; do
  curl -s http://localhost:7000/gateway/api/courses | grep "port"
done
```

## 🛡️ 安全特性

### 1. 防止直接後端調用
- 所有後端服務驗證`X-Internal-Gateway-Token`
- 令牌值：`9801919d-b188-42ab-bb2d-7243aba370aa`
- 只有通過網關的請求才被接受

### 2. JWT認證
```bash
# 帶JWT令牌的請求
curl -H "Authorization: Bearer {jwt-token}" \
     -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa" \
     http://localhost:7000/gateway/api/students
```

### 3. 速率限制保護
- 每12秒最多4個請求
- 超出限制返回HTTP 503
- 防止DDoS攻擊和資源耗盡

## 📚 學習資源

### 1. 文檔結構
```
├── ApiGateway/README.md      # 網關英文文檔
├── ApiGateway/README_CN.md   # 網關中文文檔
├── StudentApi/Readme.md      # Student API英文文檔  
├── StudentApi/Readme_CN.md   # Student API中文文檔
├── CourseApi/Readme.md       # Course API英文文檔
├── CourseApi/Readme_CN.md    # Course API中文文檔
└── README.md                 # 本項目主文檔
```

### 2. 關鍵概念
- **YARP (Yet Another Reverse Proxy)**：微軟官方的反向代理庫
- **金絲雀部署**：逐步推出新版本，降低風險
- **負載均衡**：在不同服務實例間分配流量
- **會話親和性**：同一用戶的請求路由到相同後端
- **分布式追蹤**：跨服務請求的端到端追蹤

### 3. 相關技術
- **.NET 8.0**：跨平台開發框架
- **OpenTelemetry**：可觀測性標準
- **JWT (JSON Web Tokens)**：認證標準
- **Bruno**：API測試工具

## 🚨 故障排除

### 常見問題

1. **服務啟動失敗**
   ```bash
   # 檢查端口占用
   netstat -ano | findstr :7000
   
   # 檢查.NET SDK版本
   dotnet --version
   ```

2. **網關路由錯誤**
   - 確認所有後端服務已啟動
   - 檢查`appsettings.json`中的路由配置
   - 驗證健康檢查端點可訪問

3. **認證失敗**
   - 確認JWT令牌有效
   - 檢查`X-Internal-Gateway-Token`是否正確
   - 查看網關日志中的詳細錯誤信息

### 日志查看
```bash
# 網關日志（調試級別）
# 查看ApiGateway/appsettings.json中的Logging配置
```

## 🔮 未來擴展

### 計劃功能
1. **Swagger/OpenAPI集成**：自動API文檔生成
2. **Prometheus指標**：監控指標導出
3. **配置管理**：動態配置更新
4. **多租戶支持**：租戶隔離的路由和策略
5. **WebSocket支持**：實時通信

### 擴展方向
1. **添加新服務**：按照現有模式添加更多微服務
2. **身份提供者**：集成Keycloak或Auth0
3. **消息隊列**：集成RabbitMQ或Kafka
4. **數據庫集成**：替換內存存儲為真實數據庫

## 🤝 貢獻指南

### 代碼規範
- 遵循.NET編碼規範
- 所有公共API添加XML文檔注釋
- 重要配置添加雙語注釋

### 文檔要求
- 所有新功能需要更新相關README文件
- 保持中英文文檔同步更新
- 代碼示例要完整且可運行

### 測試要求
- 新功能需要添加對應的Bruno測試
- 重要變更需要更新服務啟動腳本

## 📄 許可證

本項目采用MIT許可證。詳見項目根目錄的LICENSE文件。

## 🙏 致謝

- **YARP團隊**：提供優秀的反向代理庫
- **.NET社區**：豐富的生態系統和工具
- **OpenTelemetry項目**：標準化可觀測性

---

**重要提示**：本項目主要用於演示和學習目的。生產環境使用時，請根據實際需求進行安全加固和性能優化。

## 📞 支持與反饋

如有問題或建議，請通過項目Issue頁面提交反饋。
