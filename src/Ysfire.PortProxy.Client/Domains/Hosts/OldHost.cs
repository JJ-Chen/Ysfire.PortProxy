namespace Ysfire.PortProxy.Domains.Hosts;

/// <summary>
/// 原主机定义，用于“导入”
/// </summary>
public class OldHost
{
    public string alias { get; set; }
    public string host { get; set; }
    public int port { get; set; }
    public string type { get; set; }
    public bool executable { get; set; }
    public string pattern { get; set; }
}