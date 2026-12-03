namespace MonitoringFieldTeam.Entities;

public sealed class Relatorio : EntityBase
{
  public String Arquivo { get; set; }
  public String Piscina { get; set; }
  public DateOnly Referencia { get; set; }
  public Int32 RecursosQnt { get; set; }
  public Int32 ServicosQnt { get; set; }
}
