namespace RabbitMqDemo.Api.Models;

public class InventoryMessage
{
    public int ServerId { get; set; }

    public string ServerName { get; set; } = string.Empty;

    public List<InstalledSoftware> InstalledSoftware { get; set; } = [];
}

public class InstalledSoftware
{
    public string Name { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;
}
