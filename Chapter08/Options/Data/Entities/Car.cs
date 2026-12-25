namespace Cars.Data.Entities;

public class Car
{
    public int id { get; set; }
    public required string name { get; set; }
    public required string mpg { get; set; }
    public required string cylinders { get; set; }
    public required string displacement { get; set; }
    public required string horsepower { get; set; }
    public required string weight { get; set; }
    public required string acceleration { get; set; }
    public required string model_year { get; set; }
    public required string origin { get; set; }
    public int? is_deleted { get; set; }
}
