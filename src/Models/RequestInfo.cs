namespace MonitoringFieldTeam.Models;

public class RequestInfo
{
  public String[] info { get; set; }
  public Int64 nota { get; set; }
  public Int64 aid { get; set; }
  public RequestInfo(String[] info, Int64 nota, Int64 aid = 0)
  {
    this.info = info;
    this.nota = nota;
    this.aid = aid;
  }
}
