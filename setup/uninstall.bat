set serviceName=PortProxy

sc stop   %serviceName% 
sc delete %serviceName% 

pause