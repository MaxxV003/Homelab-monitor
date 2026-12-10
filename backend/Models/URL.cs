namespace Backend.Models;

public class URL
{
  public string Url { get; private set; }
  public DateTime? LastHealthCheck { get; private set; }
  public bool IsHealthy { get; private set; }

  public URL(string link)
  {
    Url = link;
    LastHealthCheck = null;
    IsHealthy = true;
  }
}
