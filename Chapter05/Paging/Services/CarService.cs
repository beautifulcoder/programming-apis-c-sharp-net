using Cars.Data.Entities;
using Cars.Data.Interfaces;

namespace Cars.Services
{
    public class CarService(ICarRepository _carRepository) : ICarService
    {
        public async Task<IEnumerable<Car>> Get(bool returnDeletedRecords, int pageNumber, int pageSize)
        {
            return await _carRepository.Get(returnDeletedRecords, pageNumber, pageSize);
        }

        public async Task<Car> Get(int id)
        {
            if (id == 0)
            {
                throw new Exception("Invalid Id");
            }
            return await _carRepository.Get(id);
        }

        public async Task<Car> Insert(Car car)
        {
            var newId = await _carRepository.UpsertAsync(car);
            if (newId > 0)
            {
                car.id = newId;
            }
            else
            {
                throw new Exception("Failed to insert car");
            }
            return car;
        }

        public async Task<Car> Update(Car car)
        {
            if (car.id == 0)
            {
                throw new Exception("Id must be set");
            }

            var oldId = car.id;

            var newId = await _carRepository.UpsertAsync(car);

            if (newId != oldId)
            {
                throw new Exception("Failed to update car");
            }
            return car;
        }

        public async Task Delete(int id)
        {
            var car = await _carRepository.Get(id);

            if (car == null)
            {
                throw new Exception("Car not found");
            }

            await _carRepository.DeleteAsync(id);

            return;
        }
    }
}
