namespace Backend.Models;

public class URL
{
  public string Url { get; private set; }
  public DateTime? LastHealthCheck { get; private set; }
  public bool IsHealthy { get; private set; }

  public URL(string url)
  {
    Url = url;
    LastHealthCheck = null;
    IsHealthy = true;
  }
}
