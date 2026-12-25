namespace Cars.Data.DTOs
{
    public class CarDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Mpg { get; set; }
        public required string Cylinders { get; set; }
        public required string Displacement { get; set; }
        public required string Horsepower { get; set; }
        public required string Weight { get; set; }
        public required string Acceleration { get; set; }
        public required string ModelYear { get; set; }
        public required string Origin { get; set; }
        public int? Is_Deleted { get; set; } = 0;
        public List<OptionsDto> Options { get; set; } = [];
    }
}
