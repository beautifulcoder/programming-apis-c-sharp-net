namespace Cars.Data.DTOs;

public class CarDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Mpg { get; set; } = null!;
    public string Cylinders { get; set; } = null!;
    public string Displacement { get; set; } = null!;
    public string Horsepower { get; set; } = null!;
    public string Weight { get; set; } = null!;
    public string Acceleration { get; set; } = null!;
    public string ModelYear { get; set; } = null!;
    public string Origin { get; set; } = null!;
}
