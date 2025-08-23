namespace TuberTreats.Models.DTOs;



public class DriverDTO
{
  public int Id { get; set; }
  public string Name { get; set; }
  public List<OrderDTO> TuberDeliveries { get; set; } = new();
}
