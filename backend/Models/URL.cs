namespace Backend.Models;

public class URL
{
  public int ID { get; private set; }
  public string Url { get; set; }
  public DateTime? LastHealthCheck { get; set; }
  public bool IsHealthy { get; set; }
  private static int InstanceID = 0;

  public URL(string url)
  {
    ID = InstanceID;
    Url = url;
    LastHealthCheck = null;
    IsHealthy = true;

    InstanceID++;
  }

}
