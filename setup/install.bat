set serviceName=PortProxy
set serviceFilePath="C:\apps\PortProxy\Server\Ysfire.PortProxy.Server.exe"
set serviceDescription=PortProxy

sc create %serviceName% BinPath=%serviceFilePath%
sc config %serviceName% start=auto  
sc description %serviceName% %serviceDescription%
sc start %serviceName%

pause
