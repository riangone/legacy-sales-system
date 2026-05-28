# Legacy Sales System

这是一个传统的销售管理系统（VB.NET），作为 Legacy Web AI Wrapper 项目的演示目标。

## 项目概览

- **技术栈**: VB.NET (.NET 10 Windows)
- **数据库**: SQLite (via Microsoft.Data.Sqlite)
- **主要模块**:
  - `MainForm`: 主界面
  - `MitsumoriForm`: 估价单管理
  - `UriageForm`: 销售额管理
  - `SeikyuForm`: 账单管理
  - `TokuisakiForm`: 客户管理
  - `ShohinForm`: 商品管理
- **功能**:
  - 基础的 CRUD 操作
  - 使用 `DbManager` 进行数据持久化
  - 提供 `DataSeeder` 用于初始化测试数据

## 开发与运行

### 环境要求
- .NET 10 SDK
- Windows (由于使用了 WinForms/Windows 目标)

### 编译
```bash
dotnet build LegacySalesSystem/LegacySalesSystem.vbproj
```

### 运行
```bash
dotnet run --project LegacySalesSystem/LegacySalesSystem.vbproj
```

## AI 集成说明

该系统通过 [AiExtension](https://github.com/riangone/ai-proxy-server) 进行智能化增强。AI 代理能够：
1. 解析发票/报表图片。
2. 自动匹配该系统表单中的字段（如客户名、商品、金额等）。
3. 自动执行数据录入流程。
