using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Repositories.Implementations
{
    internal class SupplierRepository : ISupplierRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<SupplierRepository> _logger;

        public SupplierRepository(DataContext context, ILogger<SupplierRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Supplier> ReadSuppliers()
        {
            _logger.LogInformation("Получение списка поставщиков");
            try
            {
                return _context.Suppliers.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка поставщиков");
                throw;
            }
        }

        public Supplier ReadSupplierById(int id)
        {
            _logger.LogInformation("Получение поставщика по идентификатору {Id}", id);
            try
            {
                return _context.Suppliers.AsNoTracking().First(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении поставщика с Id={Id}", id);
                throw;
            }
        }

        public void CreateSupplier(Supplier supplier)
        {
            _logger.LogInformation("Добавление поставщика: {Name}", supplier.Name);
            try
            {
                _context.Suppliers.Add(supplier);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                _context.Entry(supplier).State = EntityState.Detached;
                _logger.LogError(ex, "Ошибка при добавлении поставщика");
                throw;
            }
        }

        public void UpdateSupplier(Supplier supplier)
        {
            _logger.LogInformation("Обновление поставщика с Id={Id}", supplier.Id);
            Supplier? existing = null;
            try
            {
                existing = _context.Suppliers.First(s => s.Id == supplier.Id);
                _context.Entry(existing).CurrentValues.SetValues(supplier);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                if (existing != null)
                {
                    _context.Entry(existing).State = EntityState.Unchanged;
                }

                _logger.LogError(ex, "Ошибка при обновлении поставщика с Id={Id}", supplier.Id);
                throw;
            }
        }

        public void DeleteSupplier(int id)
        {
            _logger.LogInformation("Удаление поставщика с Id={Id}", id);
            Supplier? existing = null;
            try
            {
                existing = _context.Suppliers.Find(id);
                if (existing != null)
                {
                    _context.Suppliers.Remove(existing);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (existing != null)
                {
                    _context.Entry(existing).State = EntityState.Unchanged;
                }

                _logger.LogError(ex, "Ошибка при удалении поставщика с Id={Id}", id);
                throw;
            }
        }
    }
}