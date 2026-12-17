using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Repositories.Implementations
{
    internal class SellerRepository : ISellerRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<SellerRepository> _logger;

        public SellerRepository(DataContext context, ILogger<SellerRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Seller> ReadSellers()
        {
            _logger.LogInformation("Получение списка продавцов");
            try
            {
                return _context.Sellers.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка продавцов");
                throw;
            }
        }

        public Seller ReadSellerById(int id)
        {
            _logger.LogInformation("Получение продавца по идентификатору {Id}", id);
            try
            {
                return _context.Sellers.AsNoTracking().First(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении продавца с Id={Id}", id);
                throw;
            }
        }

        public void CreateSeller(Seller seller)
        {
            _logger.LogInformation("Добавление продавца: {FirstName} {LastName}", seller.FirstName, seller.LastName);
            try
            {
                _context.Sellers.Add(seller);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                _context.Entry(seller).State = EntityState.Detached;
                _logger.LogError(ex, "Ошибка при добавлении продавца");
                throw;
            }
        }

        public void UpdateSeller(Seller seller)
        {
            _logger.LogInformation("Обновление продавца с Id={Id}", seller.Id);
            Seller? existing = null;
            try
            {
                existing = _context.Sellers.First(s => s.Id == seller.Id);
                _context.Entry(existing).CurrentValues.SetValues(seller);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                if (existing != null)
                {
                    _context.Entry(existing).State = EntityState.Unchanged;
                }

                _logger.LogError(ex, "Ошибка при обновлении продавца с Id={Id}", seller.Id);
                throw;
            }
        }

        public void DeleteSeller(int id)
        {
            _logger.LogInformation("Удаление продавца с Id={Id}", id);
            Seller? existing = null;
            try
            {
                existing = _context.Sellers.Find(id);
                if (existing != null)
                {
                    _context.Sellers.Remove(existing);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (existing != null)
                {
                    _context.Entry(existing).State = EntityState.Unchanged;
                }

                _logger.LogError(ex, "Ошибка при удалении продавца с Id={Id}", id);
                throw;
            }
        }
    }
}