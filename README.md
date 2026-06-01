# Cathay Bitcoin API

ASP.NET Core 8.0 Web API，實作幣別 DB 維護功能與 CoinDesk 比特幣匯率查詢。

## 功能說明

- **幣別維護 API**：查詢（依代碼排序）、新增、修改、刪除
- **CoinDesk 原始 API**：呼叫外部 API 並回傳原始資料（失敗時使用 mock data）
- **CoinDesk 轉換 API**：格式化時間（yyyy/MM/dd HH:mm:ss）、加入幣別中文名稱、依代碼排序

## 加分題實作說明

| 項目 | 說明 |
|------|------|
| ✅ Request/Response Log | `RequestLoggingMiddleware` 印出每個 API 的 request body 與 response body |
| ✅ Error handling | `ErrorHandlingMiddleware` 統一處理例外並回傳標準格式 |
| ✅ Swagger UI | 啟動後開啟 `http://localhost:5000` 即可瀏覽 |
| ✅ Design Pattern | Repository Pattern + Service Layer Pattern |
| ✅ Docker | 提供 `Dockerfile` 與 `docker-compose.yml` |

## 建立資料表 SQL 語法（SQL Server）

```sql
CREATE TABLE Currencies (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    Code        NVARCHAR(10)    NOT NULL,
    ChineseName NVARCHAR(50)    NOT NULL,
    CreatedAt   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_Currencies_Code UNIQUE (Code)
);

INSERT INTO Currencies (Code, ChineseName, CreatedAt, UpdatedAt) VALUES
(N'EUR', N'歐元', GETUTCDATE(), GETUTCDATE()),
(N'GBP', N'英鎊', GETUTCDATE(), GETUTCDATE()),
(N'USD', N'美元', GETUTCDATE(), GETUTCDATE());
```

> 本專案在 macOS 使用 **SQLite** 作為開發資料庫（LocalDB 僅支援 Windows）。
> 若在 Windows 執行，可將 `appsettings.json` 的連線字串改為 SQL Server LocalDB：
> ```json
> "ConnectionStrings": {
>   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CathayBitcoinDb;Trusted_Connection=True;"
> }
> ```
> 並將 `Program.cs` 中的 `UseSqlite` 改為 `UseSqlServer`，以及安裝 `Microsoft.EntityFrameworkCore.SqlServer`。

## 快速啟動

### 本機執行

```bash
# 還原套件並執行
dotnet run --project CathayBitcoinApi

# 開啟 Swagger UI
open http://localhost:5000
```

### Docker 執行

```bash
docker-compose up --build
# 開啟 http://localhost:8080
```

### 執行單元測試

```bash
dotnet test CathayBitcoinApi.Tests
```

## API 端點

| Method | Path | 說明 |
|--------|------|------|
| GET | `/api/currency` | 查詢所有幣別（依代碼排序） |
| GET | `/api/currency/{id}` | 查詢單一幣別 |
| POST | `/api/currency` | 新增幣別 |
| PUT | `/api/currency/{id}` | 修改幣別中文名稱 |
| DELETE | `/api/currency/{id}` | 刪除幣別 |
| GET | `/api/coindesk/raw` | CoinDesk 原始資料 |
| GET | `/api/coindesk/transformed` | CoinDesk 轉換後資料 |

## 專案結構

```
CathayBitcoinApi/
├── Controllers/       # API 控制器
├── Data/              # DbContext
├── DTOs/              # 資料傳輸物件
├── Middleware/        # Logging、Error Handling
├── Migrations/        # EF Core 資料庫遷移
├── Models/            # 資料模型
├── Repositories/      # Repository Pattern（ICurrencyRepository）
├── Services/          # Service Layer（ICurrencyService、ICoindeskService）
└── Program.cs
CathayBitcoinApi.Tests/
├── CurrencyServiceTests.cs
├── CoindeskServiceTests.cs
└── CurrencyControllerTests.cs
```
