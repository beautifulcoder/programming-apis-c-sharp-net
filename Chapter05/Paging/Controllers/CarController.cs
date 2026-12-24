using System.Net.Mime;
using AutoMapper;
using Cars.Data.DTOs;
using Cars.Data.Entities;
using Cars.Data.Interfaces;
using Cars.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cars.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarController(
        ICarService _carService,
        IMapper _mapper) : ControllerBase
    {

        /// <summary>
        /// Get all the cars in the Database 
        /// </summary>
        /// <param name="returnDeletedRecords">If true, the method will return all the records</param> 
        /// <param name="pageOffset">which page to display</param>
        /// <param name="pageSize">how many records to display per page</param>
        /// <response code="200">Cars returned</response>
        /// <response code="404">Specified Car not found</response>
        /// <response code="500">An Internal Server Error prevented the request from being executed.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarDto>>> Get(
            [FromQuery] bool showDeleted = false,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1)
            {
                return BadRequest("pageNumber must be greater than zero.");
            }

            if (pageSize < 1)
            {
                return BadRequest("pageSize must be greater than zero.");
            }

            var cars = await _carService.Get(showDeleted, pageNumber, pageSize);
            return Ok(cars.Select(car => _mapper.Map<CarDto>(car)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarDto>> Get(int id)
        {
            var car = await _carService.Get(id);
            if (car == null)
            {
                return NotFound();
            }
            return _mapper.Map<CarDto>(car);
        }

        [HttpPost]
        public async Task<ActionResult<CarDto>> Insert([FromBody] CarDto carAsDto)
        {
            try
            {
                if (carAsDto == null)
                {
                    return BadRequest("No car was provided");
                }

                var carToInsert = _mapper.Map<Car>(carAsDto);
                var insertedCar = await _carService.Insert(carToInsert);
                var insertedCarDto = _mapper.Map<CarDto>(insertedCar);
                var location = $"https://localhost:5001/car/{insertedCarDto.Id}";
                return Created(location, insertedCarDto);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CarDto car)
        {
            try
            {
                await _carService.Update(_mapper.Map<Car>(car));
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }

            return NoContent();
        }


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
