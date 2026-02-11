using Microsoft.Extensions.Options;
using Serilog;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Ysfire.PortProxy.Domains.Users;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Tcp;

namespace Ysfire.PortProxy.HostedServices;

public class TcpServerService(IOptions<AppSettings> options, TcpRequestStrategyFactory factory, UserManager userManager) : BackgroundService
{
    private readonly AppSettings _appSettings = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TcpListener? server = null;

        try
        {
            int port = _appSettings.ListenPort;
            IPAddress localAddr = IPAddress.Parse(_appSettings.ListenAddress);
            server = new TcpListener(localAddr, port);

            server.Start();
            Log.Information($"Server {server.Server.LocalEndPoint} Listening...");

            byte[] bytes = new byte[1024];

            while (!stoppingToken.IsCancellationRequested)
            {
                TcpClient client = await server.AcceptTcpClientAsync(stoppingToken);
                Log.Information($"Client {client.Client.RemoteEndPoint} Connected!");

                _ = Task.Run(() =>
                {
                    try
                    {
                        var data = string.Empty;
                        NetworkStream stream = client.GetStream();
                        int i;

                        while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
                        {
                            // Request
                            data = Encoding.UTF8.GetString(bytes, 0, i);
                            var request = JsonSerializer.Deserialize<TcpRequest>(data);
                            var response = string.Empty;

                            if (request is not null && userManager.ValidPassword(request.UserName, request.Password))
                            {
                                // Do Logic
                                var strategy = factory.Create(request.Method);
                                var context = new TcpRequestContext(strategy, request.JsonParam);
                                response = context.Execute();
                            }
                            else
                            {
                                var errorResponse = new TcpResponse(false, "错误提示", "用户名或密码错误！");
                                response = JsonSerializer.Serialize(errorResponse);
                            }

                            // Response
                            byte[] msg = Encoding.UTF8.GetBytes(response);
                            stream.Write(msg, 0, msg.Length);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "TCP client handling failed.");
                    }
                    finally
                    {
                        client.Close();
                    }
                }
                );
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (SocketException e)
        {
            Log.Error($"SocketException: {e.Message}");
        }
        finally
        {
            server?.Stop();
        }
    }
}