using MonitoringFieldTeam.Entities;
namespace MonitoringFieldTeam.Tests;

public class EntityToStringTest
{
  [Fact]
  public void TestToStringOverride()
  {
    var entity = new Finalizacao
    {
      Identificador = 0,
      ServicoId = 1234567890,
      Codigo = "20.5 - Negociação de Débitos",
      Quantidade = 1,
    };
    Assert.Equal(@"ServicoId: 1234567890
Codigo: 20.5 - Negociação de Débitos
Quantidade: 1
", entity.ToString());
  }
}
