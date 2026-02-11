# Port Proxy

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

轻量级 TCP 端口代理工具，用于远程服务访问与调试。

**[English](docs/README.en.md) | [中文](#中文)**

---

## 中文

### 一、项目简介

Port Proxy 是一款轻量级的端口代理工具，基于 TCP 通信协议，旨在解决服务器和数据库部署在内网环境下的本地开发和调试问题。

#### 核心特性

- **端口租赁**：向服务端申请内网服务的代理端口（临时有效）
- **主机管理**：支持添加、编辑、删除和搜索主机配置
- **灵活连接**：支持 SSH、RDP 等多种连接方式，自定义命令格式
- **Windows 原生**：基于 Windows PortProxy，原生集成操作系统功能

---

### 二、技术栈

| 组件 | 技术 | 版本 |
|------|------|------|
| 客户端 | WPF + Prism MVVM | .NET 10 |
| 服务端 | 控制台应用 | .NET 10 |
| 数据存储 | JSON 文件 | - |
| 通信协议 | TCP | - |

---

### 三、快速开始

#### 系统要求

- Windows 7 SP1 或更高版本
- .NET 10 Runtime

#### 安装与部署

1. **客户端**：下载 Release 版本，解压后直接运行 `Ysfire.PortProxy.Client.exe`
2. **服务端**：
   - 开发环境：直接运行 `Ysfire.PortProxy.Server.exe`
   - 生产环境：使用 `setup` 目录中的部署脚本安装为 Windows 服务

#### 服务端 Windows Service 部署（可选）

> 该部署脚本仅针对服务端项目。详细说明见 [docs/Server.md](docs/Server.md)。

1. 将 `Ysfire.PortProxy.Server.exe` 放置到 `C:\apps\PortProxy\Server\`，或修改 [setup/install.bat](setup/install.bat) 中的 `serviceFilePath`。
2. 以管理员身份打开 PowerShell 或 CMD，执行：

```powershell
setup\install.bat
```

3. 需要卸载服务时执行：

```powershell
setup\uninstall.bat
```

4. 可在 `services.msc` 中查看服务名称 `PortProxy` 的状态。

#### 初始配置

1. 启动客户端后，切换至 `系统设置` 模块
2. 填写服务端地址、端口、用户名和密码
3. 点击 `测试连接` 验证连通性
4. 切换至 `主机管理` 模块，添加需要代理的主机信息

---

### 四、使用指南

#### 1. 系统设置

**功能说明**：配置客户端与服务端的连接参数。

**配置项**：
- 服务器地址：仅支持数字 IP 地址
- 端口：仅支持数字格式
- 用户名：服务端配置的用户账户
- 密码：服务端配置的用户密码
- 记住密码：勾选后将加密保存密码，下次启动时自动加载

**功能点**：

##### 测试连接

填写完配置项后，点击 `测试连接` 按钮验证客户端与服务端的连通性。

##### 修改密码

点击 `修改密码` 按钮，输入原密码与新密码，点击确认完成密码修改。修改成功后将清除本地保存的密码。

> **注意**：修改密码前，需保证测试连接成功。

---

#### 2. 主机管理

**功能说明**：维护代理主机列表，支持增删改查操作。

**功能点**：

##### 搜索

在上方搜索框输入关键字，点击搜索按钮即可对主机列表进行过滤。

##### 新增主机

点击 `新增主机` 按钮，填写主机信息后点击 `保存`：

- **主机名称**：主机的识别名称
- **主机地址**：内网服务器地址（IP）
- **端口**：内网服务端口（仅支持数字）
- **连接类型**：SSH、RDP 或自定义
- **命令格式**：指定连接时执行的命令模板
- **命令可执行**：勾选后自动执行返回的命令

##### 修改主机

选择左侧列表中的主机，在右侧编辑页面修改信息后点击 `保存` 即可。

##### 删除主机

选择左侧列表中的主机，点击 `删除主机` 按钮，确认后即可删除。

##### 命令格式说明

###### 关键字替换

命令格式支持以下关键字，在连接时将自动替换为实际值：

- `{host}`：代理服务器地址
- `{port}`：代理服务器端口

###### 默认命令模板

- **SSH**：`ssh root@{host} -p {port}`
- **RDP**：`mstsc /v:{host}:{port}`
- **Other**：自定义格式，不做自动处理

###### 命令可执行

- 勾选 `命令可执行` 时，命令格式不可为空
- 启用此选项后，获取连接命令时将自动执行该命令

---

#### 3. 连接（主界面）

**功能说明**：向服务端申请端口代理，并获取连接命令。

**功能点**：

##### 搜索

在下拉框中输入关键字，可实时过滤主机列表。

##### 连接

选择主机后，点击 `连接` 按钮向服务端申请代理端口。申请成功后：

1. 返回包含代理地址和端口的连接命令
2. 点击文本框右侧 `复制` 按钮可复制命令到剪贴板
3. 若主机配置了 `命令可执行`，命令将自动执行

---

### 五、项目结构

```
src/
├── Ysfire.PortProxy.Client/          # WPF 客户端
│   ├── Views/                        # 视图层
│   ├── ViewModels/                   # ViewModel 层
│   ├── Services/                     # 业务服务
│   └── App.xaml                      # 应用程序入口
├── Ysfire.PortProxy.Server/          # 服务端应用
│   ├── Services/                     # TCP 服务实现
│   └── Program.cs                    # 服务启动点
├── Ysfire.PortProxy.Domains/         # 共享领域模型
└── Ysfire.PortProxy.Shared/          # 共享工具类
```

---

### 六、开发指南

#### 构建项目

```powershell
dotnet build
```

#### 运行客户端

```powershell
dotnet run --project src/Ysfire.PortProxy.Client
```

#### 运行服务端

```powershell
dotnet run --project src/Ysfire.PortProxy.Server
```

---

### 七、常见问题

**Q: 代理端口的有效期是多久？**  
A: 根据服务端配置，通常为 2 天内有效。请在过期前重新申请。

**Q: 如何在 Windows 上将服务端运行为服务？**  
A: 使用 `setup` 目录中的 `install.bat` 脚本进行安装，`uninstall.bat` 脚本卸载。

**Q: 支持哪些操作系统？**  
A: 当前版本仅支持 Windows 平台，因为依赖 Windows PortProxy 功能。

---

### 八、贡献指南

欢迎提交 Issue 和 Pull Request！请确保：

- 代码遵循项目现有的编码规范
- 新功能包含相应的文档更新
- 提交信息清晰明了

---

### 九、许可证

本项目采用 MIT 许可证。详见 [LICENSE](./LICENSE) 文件。

---

