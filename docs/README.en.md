# Port Proxy

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](../LICENSE)

A lightweight TCP-based port proxy tool for remote service access and debugging.

**[English](#port-proxy) | [中文](../README.md#%E4%B8%AD%E6%96%87)**

---

## Project Overview

Port Proxy is a lightweight port proxy tool based on TCP protocol, designed to facilitate local development and debugging when servers and databases are deployed in internal networks.

### Key Features

- **Port Leasing**: Request proxy ports for internal network services from the server (with temporary validity)
- **Host Management**: Support for adding, editing, deleting, and searching host configurations
- **Flexible Connection**: Support for SSH, RDP, and other connection methods with customizable command formats
- **Windows Native**: Built on Windows PortProxy, native integration with operating system features

---

## Tech Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| Client | WPF + Prism MVVM | .NET 10 |
| Server | Console Application | .NET 10 |
| Storage | JSON Files | - |
| Protocol | TCP | - |

---

## Quick Start

### System Requirements

- Windows 7 SP1 or later
- .NET 10 Runtime

### Installation

1. **Client**: Download the Release version, extract and run `Ysfire.PortProxy.Client.exe`
2. **Server**:
   - Development: Run `Ysfire.PortProxy.Server.exe` directly
   - Production: Use deployment scripts in the `setup` directory to install as a Windows service

### Windows Service Deployment (Server, optional)

- Scripts are located in `setup/`.
- Update `serviceFilePath` in `setup/install.bat` or place the server executable at `C:\apps\PortProxy\Server\`.
- Run `setup/install.bat` as Administrator, and uninstall via `setup/uninstall.bat`.
- See [Server Service Deployment](Server.en.md) for details.

### Initial Setup

1. Launch the client and navigate to `System Settings`
2. Enter server address, port, username, and password
3. Click `Test Connection` to verify connectivity
4. Switch to `Host Management` and add host information

---

## User Guide

### 1. System Settings

Configure connection parameters between client and server.

**Configuration Items**:
- Server Address: Numeric IP format only
- Port: Numeric format only
- Username: User account configured on server
- Password: User password configured on server
- Remember Password: Save encrypted password locally

**Features**:

- **Test Connection**: Verify client-server connectivity
- **Change Password**: Update server credentials

---

### 2. Host Management

Manage proxy host list with CRUD operations.

**Features**:

- **Search**: Filter hosts by keyword
- **Add Host**: Create new proxy host configuration
- **Edit Host**: Modify existing host settings
- **Delete Host**: Remove host from list

**Command Format**:

Supports keyword replacement:
- `{host}`: Proxy server address
- `{port}`: Proxy server port

Default templates:
- SSH: `ssh root@{host} -p {port}`
- RDP: `mstsc /v:{host}:{port}`

---

### 3. Connection (Main Window)

Request port proxy from server and execute connection commands.

**Features**:

- **Search**: Real-time host filtering
- **Connect**: Request proxy port and execute connection command

---

## Project Structure

```
src/
├── Ysfire.PortProxy.Client/          # WPF Client
│   ├── Views/                        # View Layer
│   ├── ViewModels/                   # ViewModel Layer
│   ├── Services/                     # Business Services
│   └── App.xaml                      # Application Entry Point
├── Ysfire.PortProxy.Server/          # Server Application
│   ├── Services/                     # TCP Service Implementation
│   └── Program.cs                    # Server Startup
├── Ysfire.PortProxy.Domains/         # Shared Domain Models
└── Ysfire.PortProxy.Shared/          # Shared Utilities
```

---

## Development Guide

### Build

```powershell
dotnet build
```

### Run Client

```powershell
dotnet run --project src/Ysfire.PortProxy.Client
```

### Run Server

```powershell
dotnet run --project src/Ysfire.PortProxy.Server
```

---

## FAQ

**Q: How long are proxy ports valid?**  
A: Typically 2 days, depending on server configuration.

**Q: How to run the server as a Windows service?**  
A: Use `install.bat` in the `setup` directory for installation and `uninstall.bat` for uninstallation.

**Q: Which operating systems are supported?**  
A: Currently Windows platform only, as it relies on Windows PortProxy functionality.

---

## Contributing

Contributions are welcome! Please ensure:

- Code follows existing conventions
- New features include documentation updates
- Commit messages are clear and descriptive

---

## License

This project is licensed under the MIT License. See [LICENSE](../LICENSE) file for details.
