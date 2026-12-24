using Cars.Data.Entities;
using Cars.Data.DTOs;
using Cars.Data.Interfaces;
using Cars.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cars.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarController(
        ICarService _carService) : ControllerBase
    {

        [HttpGet]
        public async Task<IEnumerable<CarDto>> GetAll(bool returnDeletedRecords = false)
        {
            var cars = await _carService.GetAll(returnDeletedRecords);
            return cars.Select(ToDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarDto>> Get(int id)
        {
            var car = await _carService.Get(id);
            if (car == null)
            {
                return NotFound();
            }
            return ToDto(car);
        }

        [HttpPost]
        public async Task<ActionResult<CarDto>> Post([FromBody] CarDto car)
        {
            try
            {
                var insertedCar = await _carService.Insert(ToEntity(car));
                var insertedDto = ToDto(insertedCar);
                return CreatedAtAction(nameof(Get), new { id = insertedDto.Id }, insertedDto);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CarDto car)
        {
            try
            {
                await _carService.Update(ToEntity(car));
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }

            return NoContent();
        }

        private static CarDto ToDto(Car car) => new()
        {
            Id = car.Id,
            Name = car.name,
            Mpg = car.mpg,
            Cylinders = car.cylinders,
            Displacement = car.displacement,
            Horsepower = car.horsepower,
            Weight = car.weight,
            Acceleration = car.acceleration,
            ModelYear = car.model_year,
            Origin = car.origin
        };

        private static Car ToEntity(CarDto car) => new()
        {
            Id = car.Id,
            name = car.Name,
            mpg = car.Mpg,
            cylinders = car.Cylinders,
            displacement = car.Displacement,
            horsepower = car.Horsepower,
            weight = car.Weight,
            acceleration = car.Acceleration,
            model_year = car.ModelYear,
            origin = car.Origin
        };


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _carService.Delete(id);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
            return NoContent();
        }
    }
}
