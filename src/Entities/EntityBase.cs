using System.Reflection;

namespace MonitoringFieldTeam.Entities;

public abstract class EntityBase
{
  public Int32 Identificador { get; set; }
  public override string ToString()
  {
    var type = this.GetType();
    var properties = type.GetProperties(
      BindingFlags.Public |
      BindingFlags.Instance |
      BindingFlags.DeclaredOnly);
    var result = new System.Text.StringBuilder();
    foreach (var property in properties)
    {
      var value = property.GetValue(this);
      if (value is null) continue;
      result.Append(property.Name);
      result.Append(": ");
      result.Append(value);
      result.Append(Environment.NewLine);
    }
    return result.ToString();
  }
}
