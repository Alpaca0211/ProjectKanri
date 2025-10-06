# プロジェクト管理プラットフォーム (試作)

このアプリは ASP.NET Core 9 + Identity + EF Core (SQLite) を用いたプロジェクト/タスク管理の試作実装です。

## 主な機能
- ユーザー登録/ログイン (メール確認必須設定) ※開発では Seed で admin@example.com 作成
- プロジェクト CRUD
- タスク CRUD / ステータス・優先度 / コメント / ファイル添付 (wwwroot/uploads)
- 通知 (簡易: DB にレコード保存し一覧表示)
- ダッシュボード (進捗集計)
- 役割 (Admin, ProjectManager, Member) の初期シード

## セットアップ
```cmd
cd WebApplication1
dotnet build
# 既存 app.db を削除する場合:
del app.db
# マイグレーション作成 (必要に応じて)
dotnet ef migrations add InitExtended
# DB 反映
dotnet ef database update
# 実行
dotnet run
```
初期管理者: admin@example.com / Admin#123

## 今後の拡張案
- メール送信 (SendGrid など) による本当のメール通知
- SignalR を用いたリアルタイム通知
- ファイル削除/容量制限/ウイルススキャン
- プロジェクトメンバー管理 (中間テーブル) と閲覧権限制御強化
- グラフ表示 (Chart.js) の導入
- 詳細な監査ログ

## デプロイ (Azure App Service 例)
### 1. 推奨: Azure SQL への移行
SQLite は App Service スケール/複数インスタンスに不向きなため、本番では Azure SQL などを利用してください。
接続文字列例:
```
Server=tcp:<server>.database.windows.net,1433;Initial Catalog=ProjectManagerDb;Persist Security Info=False;User ID=<user>;Password=<password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```
`ConnectionStrings__DefaultConnection` 環境変数 (App Service の Application Settings) に設定すると自動反映されます。

### 2. インフラ(Bicep)デプロイ
```
az group create -n proj-mgr-rg -l japaneast
az deployment group create -g proj-mgr-rg -f azure/infra.bicep -p webAppName=<your-webapp> enableAzureSql=true sqlAdminPassword=<StrongPw!123>
```
出力URLを控える: `https://<your-webapp>.azurewebsites.net`

### 3. アプリ発行 (ローカル)
```
cd WebApplication1
az webapp deployment source config-local-git -g proj-mgr-rg -n <your-webapp>
# もしくは publish profile ダウンロード後:
dotnet publish -c Release -o publish
# ZIP Deploy
cd publish
zip -r app.zip .
az webapp deployment source config-zip -g proj-mgr-rg -n <your-webapp> --src app.zip
```

### 4. GitHub Actions (自動)
1. `.github/workflows/azure-webapp.yml` の `AZURE_WEBAPP_NAME` を自アプリ名に変更
2. Azure Portal で Web App の「発行プロファイル」をダウンロードし `AZURE_WEBAPP_PUBLISH_PROFILE` として GitHub Secrets に登録
3. main ブランチへ push で自動デプロイ

### 5. 追加本番設定推奨
| 設定 | 内容 |
|------|------|
| `ASPNETCORE_ENVIRONMENT` | Production |
| `ConnectionStrings__DefaultConnection` | Azure SQL 接続文字列 |
| `FILEUPLOAD__MaxSizeMB` | 必要に応じ上限調整 |
| SMTP / SendGrid | メール送信実装時の API Key |

## セキュリティ強化
実装済み:
- HTTPS/HSTS
- Forwarded Headers (リバースプロキシ/Load Balancer 用)
- 主要セキュリティヘッダ (X-Content-Type-Options, X-Frame-Options, Referrer-Policy)
- Cookie Secure/HttpOnly/SameSite 設定

追加推奨:
1. Content-Security-Policy を厳格化 (インラインスクリプトを削除)
2. Data Protection キーを Azure Blob / KeyVault へ永続化
3. ログイン試行回数/ロックアウトポリシー調整 (Identity Options)
4. 監査ログ (タスク/プロジェクト操作履歴) テーブル追加
5. Azure App Service の診断ログ/アクセス制限 (IP 制限, WAF) 使用
6. Secrets を Key Vault 経由で注入 (Managed Identity)
7. アップロードファイル: MIME 検証 + AV スキャン (ClamAV/SaaS) + サイズ/総量制限

### コンテナデプロイ (任意)
```
docker build -t proj-mgr:latest .
docker run -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Production proj-mgr:latest
```

### ローカルで Azure SQL へ移行する (任意)
`UseSqlite` を外し `UseSqlServer` へ切替後:
```
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
# connection stringを appsettings.Development.json に追加
# その後
dotnet ef migrations add SqlServerInit
dotnet ef database update
```

## 変更履歴 (Deployment Docs)
- Added Dockerfile, .dockerignore
- Added Bicep infra template `azure/infra.bicep`
- Added GitHub Actions workflow for App Service deployment
- Program.cs: security headers & forwarded headers & cookie settings
