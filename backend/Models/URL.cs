namespace Backend.Models;

public class URL
{
  public int ID { get; private set; }
  public string Url { get; set; }
  public DateTime? LastHealthCheck { get; set; }
  public bool IsHealthy { get; set; }
  private static int InstanceCount = 0;

  public URL(string url)
  {
    ID = InstanceCount;
    Url = url;
    LastHealthCheck = null;
    IsHealthy = true;

    InstanceCount++;
  }

}
