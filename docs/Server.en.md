# Server Windows Service Deployment Guide

This document describes how to deploy Ysfire.PortProxy.Server as a Windows service.

---

## Scope

- Applies to the server project `Ysfire.PortProxy.Server` only
- Uses the Windows service control command `sc`

---

## Prerequisites

1. Ensure the server executable is built: `Ysfire.PortProxy.Server.exe`
2. Default deployment path is `C:\apps\PortProxy\Server\`
   - If different, update `serviceFilePath` in [setup/install.bat](../setup/install.bat)

---

## Install as a Windows Service

1. Open PowerShell or CMD as Administrator
2. Run the install script:

```powershell
setup\install.bat
```

The script creates the `PortProxy` service, sets it to auto-start, and starts it.

---

## Verify and Manage

- Open `services.msc` and locate the `PortProxy` service
- Or query with:

```powershell
sc query PortProxy
```

---

## Uninstall the Service

1. Open PowerShell or CMD as Administrator
2. Run the uninstall script:

```powershell
setup\uninstall.bat
```

---

## FAQ

**Q: Permission denied?**  
A: Make sure you run the scripts with Administrator privileges.

**Q: Service fails to start?**  
A: Check that `serviceFilePath` points to a valid `Ysfire.PortProxy.Server.exe` and required runtimes are installed.
