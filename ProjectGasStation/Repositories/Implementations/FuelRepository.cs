using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Repositories.Implementations
{
    internal class FuelRepository : IFuelRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<FuelRepository> _logger;

        public FuelRepository(DataContext context, ILogger<FuelRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Fuel> ReadFuels()
        {
            _logger.LogInformation("Получение списка топлива");
            try
            {
                return _context.Fuels.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка топлива");
                throw;
            }
        }

        public Fuel ReadFuelById(int id)
        {
            _logger.LogInformation("Получение топлива по идентификатору {Id}", id);
            try
            {
                return _context.Fuels.AsNoTracking().First(f => f.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении топлива с Id={Id}", id);
                throw;
            }
        }

        public void CreateFuel(Fuel fuel)
        {
            _logger.LogInformation("Добавление топлива: {Name}, тип {FuelType}", fuel.Name, fuel.FuelType);
            try
            {
                _context.Fuels.Add(fuel);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении топлива");
                throw;
            }
        }

        public void UpdateFuel(Fuel fuel)
        {
            _logger.LogInformation("Обновление топлива с Id={Id}", fuel.Id);
            try
            {
                var existing = _context.Fuels.First(f => f.Id == fuel.Id);
                _context.Entry(existing).CurrentValues.SetValues(fuel);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении топлива с Id={Id}", fuel.Id);
                throw;
            }
        }

        public void DeleteFuel(int id)
        {
            _logger.LogInformation("Удаление топлива с Id={Id}", id);
            Fuel? existing = null;
            try
            {
                existing = _context.Fuels.Find(id);
                if (existing != null)
                {
                    _context.Fuels.Remove(existing);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (existing != null)
                {
                    _context.Entry(existing).State = EntityState.Unchanged;
                }

                _logger.LogError(ex, "Ошибка при удалении топлива с Id={Id}", id);
                throw;
            }
        }
    }
}