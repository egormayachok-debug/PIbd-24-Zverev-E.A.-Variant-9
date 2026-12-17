using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Repositories.Implementations
{
    internal class FuelSupplyRepository : IFuelSupplyRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<FuelSupplyRepository> _logger;

        public FuelSupplyRepository(DataContext context, ILogger<FuelSupplyRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<FuelSupply> ReadFuelSupplies(
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            int? supplierId = null)
        {
            _logger.LogInformation(
                "Чтение поставок топлива. Параметры: dateFrom={DateFrom}, dateTo={DateTo}, supplierId={SupplierId}",
                dateFrom, dateTo, supplierId);
            try
            {
                var query = _context.FuelSupplies
                    .AsNoTracking()
                    .Include(x => x.Supplier)
                    .Include(x => x.FuelSupplyItems)
                        .ThenInclude(i => i.Fuel)
                    .AsQueryable();

                if (dateFrom.HasValue)
                    query = query.Where(x => x.DateReceipt >= dateFrom.Value);
                if (dateTo.HasValue)
                    query = query.Where(x => x.DateReceipt <= dateTo.Value);
                if (supplierId.HasValue)
                    query = query.Where(x => x.SupplierId == supplierId.Value);

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении поставок топлива");
                throw;
            }
        }
          

        public void CreateFuelSupply(FuelSupply fuelSupply)
        {
            _logger.LogInformation(
                "Создание поставки топлива от SupplierId={SupplierId}, позиций={ItemsCount}, дата={DateReceipt}",
                fuelSupply.SupplierId, fuelSupply.FuelSupplyItems.Count(), fuelSupply.DateReceipt);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var supply = FuelSupply.CreateOperation(
                    0,
                    fuelSupply.SupplierId,
                    Array.Empty<FuelSupplyItem>(),
                    fuelSupply.DateReceipt);

                _context.FuelSupplies.Add(supply);
                _context.SaveChanges();

                foreach (var item in fuelSupply.FuelSupplyItems)
                {
                    var newItem = FuelSupplyItem.CreateElement(0, item.FuelId, item.Count, item.PurchasePrice);
                    newItem.SetFuelSupplyId(supply.Id);
                    _context.FuelSupplyItems.Add(newItem);
                }

                _context.SaveChanges();
                transaction.Commit(); 
                _logger.LogInformation("Поставка топлива успешно сохранена, Id={Id}", supply.Id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при сохранении поставки топлива, транзакция откачена");
                throw;
            }
        }

        public void DeleteFuelSupply(int id)
        {
            _logger.LogInformation("Удаление поставки топлива с Id={Id}", id);
            try
            {
                var supply = _context.FuelSupplies.Find(id);
                if (supply != null)
                {
                    _context.FuelSupplies.Remove(supply);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении поставки топлива с Id={Id}", id);
                throw;
            }
        }
    }
}