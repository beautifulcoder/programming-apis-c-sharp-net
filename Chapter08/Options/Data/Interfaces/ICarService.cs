using Cars.Data.Entities;

namespace Cars.Data.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<Car>> GetAll(bool returnDeletedRecords = false);
        Task<Car> Insert(Car car);
        Task<Car> Update(Car car);
        Task Delete(int id);
        Task<List<CarFlat>> Get(int id);
    }
}
