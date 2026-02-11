# 服务端 Windows Service 部署指南

本文描述如何将 Ysfire.PortProxy.Server 作为 Windows 服务部署。

---

## 适用范围

- 仅针对服务端项目 `Ysfire.PortProxy.Server`
- 依赖 Windows 服务管理命令 `sc`

---

## 准备工作

1. 确保服务端可执行文件已编译生成：`Ysfire.PortProxy.Server.exe`
2. 默认部署路径为 `C:\apps\PortProxy\Server\`
   - 若路径不同，请修改 [setup/install.bat](../setup/install.bat) 中的 `serviceFilePath`

---

## 安装为 Windows 服务

1. 以管理员身份打开 PowerShell 或 CMD
2. 执行安装脚本：

```powershell
setup\install.bat
```

脚本会创建服务 `PortProxy`，设置为开机自启并启动服务。

---

## 验证与管理

- 打开 `services.msc`，找到服务名 `PortProxy`
- 或使用命令查看：

```powershell
sc query PortProxy
```

---

## 卸载服务

1. 以管理员身份打开 PowerShell 或 CMD
2. 执行卸载脚本：

```powershell
setup\uninstall.bat
```

---

## 常见问题

**Q: 提示权限不足？**  
A: 请确认使用管理员权限运行脚本。

**Q: 服务启动失败？**  
A: 检查 `serviceFilePath` 是否指向有效的 `Ysfire.PortProxy.Server.exe`，并确认运行时依赖已安装。
