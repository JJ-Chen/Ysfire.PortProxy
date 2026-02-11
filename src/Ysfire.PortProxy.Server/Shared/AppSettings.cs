namespace Ysfire.PortProxy.Shared;

public class AppSettings
{
    public string ListenAddress { get; set; }
    public int ListenPort { get; set; }
    public int MinPort { get; set; }
    public int MaxPort { get; set; }
    public int LeaseInSecend { get; set; }
    public int CheckLeaseIntervalSeconds { get; set; }
}