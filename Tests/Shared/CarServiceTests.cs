using Cars.Data.Entities;
using Cars.Data.Interfaces;
using Cars.Services;

namespace CarsUnitTests;

public class CarServiceTests
{
    private readonly FakeCarRepository _repository = new();
    private readonly CarService _service;

    public CarServiceTests()
    {
        _service = new CarService(_repository);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ListPassesFiltersToRepository(bool includeDeleted)
    {
        var cars = new[] { CreateCar(7) };
        _repository.Cars = cars;

#if PAGING
        var result = await _service.Get(includeDeleted, 3, 5);
        Assert.Equal(3, _repository.PageNumber);
        Assert.Equal(5, _repository.PageSize);
#else
        var result = await _service.GetAll(includeDeleted);
#endif

        Assert.Same(cars, result);
        Assert.Equal(includeDeleted, _repository.IncludeDeleted);
    }

    [Fact]
    public async Task GetRejectsZeroWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<Exception>(() => _service.Get(0));
        Assert.Empty(_repository.Lookups);
    }

    [Fact]
    public async Task GetReturnsRepositoryResult()
    {
#if OPTIONS
        var expected = new List<CarFlat> { CreateCarFlat() };
#else
        var expected = CreateCar(7);
#endif
        _repository.SingleResult = expected;

        var result = await _service.Get(7);

        Assert.Same(expected, result);
        Assert.Equal(new[] { 7 }, _repository.Lookups);
    }

    [Fact]
    public async Task GetReturnsMissingRepositoryResult()
    {
        var result = await _service.Get(7);

#if OPTIONS
        Assert.Empty(result);
#else
        Assert.Null(result);
#endif
        Assert.Equal(new[] { 7 }, _repository.Lookups);
    }

    [Fact]
    public async Task InsertAssignsGeneratedId()
    {
        var car = CreateCar();
        _repository.UpsertResult = 42;

        var result = await _service.Insert(car);

        Assert.Same(car, result);
        Assert.Same(car, _repository.UpsertedCar);
        Assert.Equal(42, GetId(result));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InsertRejectsUnsuccessfulUpsert(int repositoryResult)
    {
        var car = CreateCar();
        _repository.UpsertResult = repositoryResult;

        await Assert.ThrowsAsync<Exception>(() => _service.Insert(car));

        Assert.Same(car, _repository.UpsertedCar);
        Assert.Equal(0, GetId(car));
    }

#if DEFAULT_DELETED
    [Theory]
    [InlineData(null, 0)]
    [InlineData(1, 1)]
    public async Task InsertDefaultsDeletedOnlyWhenNotProvided(int? value, int expected)
    {
        var car = CreateCar();
        car.is_deleted = value;
        _repository.UpsertResult = 42;

        await _service.Insert(car);

        Assert.Equal(expected, _repository.DeletedAtUpsert);
    }
#endif

    [Fact]
    public async Task UpdateRejectsZeroIdWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<Exception>(() => _service.Update(CreateCar()));
#if CHAPTER03
        Assert.Null(_repository.UpdatedCar);
#else
        Assert.Null(_repository.UpsertedCar);
#endif
    }

    [Fact]
    public async Task UpdateReturnsCarWhenIdMatches()
    {
        var car = CreateCar(7);
#if CHAPTER03
        _repository.UpdateResult = 1;
#else
        _repository.UpsertResult = 7;
#endif

        var result = await _service.Update(car);

        Assert.Same(car, result);
#if CHAPTER03
        Assert.Same(car, _repository.UpdatedCar);
        Assert.Null(_repository.UpsertedCar);
#else
        Assert.Same(car, _repository.UpsertedCar);
#endif
    }

#if CHAPTER03
    [Fact]
    public async Task UpdateRejectsMissingCarWithoutInserting()
    {
        var car = CreateCar(7);

        await Assert.ThrowsAsync<Exception>(() => _service.Update(car));
        Assert.Same(car, _repository.UpdatedCar);
        Assert.Null(_repository.UpsertedCar);
    }
#else
    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public async Task UpdateRejectsDifferentRepositoryId(int repositoryResult)
    {
        var car = CreateCar(7);
        _repository.UpsertResult = repositoryResult;

        await Assert.ThrowsAsync<Exception>(() => _service.Update(car));
        Assert.Same(car, _repository.UpsertedCar);
    }
#endif

    [Fact]
    public async Task DeleteRejectsMissingCarWithoutDeleting()
    {
        await Assert.ThrowsAsync<Exception>(() => _service.Delete(7));

        Assert.Equal(new[] { 7 }, _repository.Lookups);
        Assert.Empty(_repository.Deletions);
    }

    [Fact]
    public async Task DeleteLooksUpAndDeletesExistingCar()
    {
#if OPTIONS
        _repository.SingleResult = [CreateCarFlat()];
#else
        _repository.SingleResult = CreateCar(7);
#endif

        await _service.Delete(7);

        Assert.Equal(new[] { 7 }, _repository.Lookups);
        Assert.Equal(new[] { 7 }, _repository.Deletions);
    }

    private static Car CreateCar(int id = 0)
    {
        var car = new Car
        {
            name = "Roadster",
            mpg = "30",
            cylinders = "4",
            displacement = "2",
            horsepower = "150",
            weight = "2500",
            acceleration = "8",
            model_year = "2024",
            origin = "USA"
        };
#if PASCAL_ID
        car.Id = id;
#else
        car.id = id;
#endif
        return car;
    }

    private static int GetId(Car car)
    {
#if PASCAL_ID
        return car.Id;
#else
        return car.id;
#endif
    }

#if OPTIONS
    private static CarFlat CreateCarFlat() => new()
    {
        name = "Roadster",
        mpg = "30",
        cylinders = "4",
        displacement = "2",
        horsepower = "150",
        weight = "2500",
        acceleration = "8",
        model_year = "2024",
        origin = "USA"
    };
#endif

    private sealed class FakeCarRepository : ICarRepository
    {
        public IEnumerable<Car> Cars { get; set; } = [];
        public bool? IncludeDeleted { get; private set; }
        public List<int> Lookups { get; } = [];
        public List<int> Deletions { get; } = [];
        public Car? UpsertedCar { get; private set; }
#if DEFAULT_DELETED
        public int? DeletedAtUpsert { get; private set; }
#endif
        public int UpsertResult { get; set; }
#if OPTIONS
        public List<CarFlat> SingleResult { get; set; } = [];
        public Task<List<CarFlat>> Get(int id)
#else
        public Car? SingleResult { get; set; }
        public Task<Car?> Get(int id)
#endif
        {
            Lookups.Add(id);
            return Task.FromResult(SingleResult);
        }

#if PAGING
        public int PageNumber { get; private set; }
        public int PageSize { get; private set; }

        public Task<IEnumerable<Car>> Get(bool returnDeletedRecords, int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            IncludeDeleted = returnDeletedRecords;
            return Task.FromResult(Cars);
        }
#elif GET_ALL
        public Task<IEnumerable<Car>> GetAll(bool returnDeletedRecords = false)
#else
        public Task<IEnumerable<Car>> Get(bool returnDeletedRecords = false)
#endif
#if !PAGING
        {
            IncludeDeleted = returnDeletedRecords;
            return Task.FromResult(Cars);
        }
#endif

        public Task<int> UpsertAsync(Car car)
        {
            UpsertedCar = car;
#if DEFAULT_DELETED
            DeletedAtUpsert = car.is_deleted;
#endif
            return Task.FromResult(UpsertResult);
        }

#if CHAPTER03
        public Car? UpdatedCar { get; private set; }
        public int UpdateResult { get; set; }

        public Task<int> UpdateAsync(Car car)
        {
            UpdatedCar = car;
            return Task.FromResult(UpdateResult);
        }
#endif

        public Task<int> DeleteAsync(int id)
        {
            Deletions.Add(id);
            return Task.FromResult(1);
        }
    }
}
