using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Repositories.Implementations
{
    internal class FuelSaleRepository : IFuelSaleRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<FuelSaleRepository> _logger;

        public FuelSaleRepository(DataContext context, ILogger<FuelSaleRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<FuelSale> ReadFuelSales(
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            int? fuelId = null,
            int? sellerId = null)
        {
            _logger.LogInformation(
                "Чтение продаж топлива. Параметры: dateFrom={DateFrom}, dateTo={DateTo}, fuelId={FuelId}, sellerId={SellerId}",
                dateFrom, dateTo, fuelId, sellerId);
            try
            {
                var query = _context.FuelSales
                    .AsNoTracking()
                    .Include(x => x.Fuel)
                    .Include(x => x.Seller)
                    .AsQueryable();



                if (dateFrom.HasValue)
                    query = query.Where(x => x.SaleDate >= dateFrom.Value);
                if (dateTo.HasValue)
                    query = query.Where(x => x.SaleDate <= dateTo.Value);
                if (fuelId.HasValue)
                    query = query.Where(x => x.FuelId == fuelId.Value);
                if (sellerId.HasValue)
                    query = query.Where(x => x.SellerId == sellerId.Value);

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении продаж топлива");
                throw;
            }
        }

        public void CreateFuelSale(FuelSale fuelSale)
        {
            _logger.LogInformation(
                "Создание продажи топлива: FuelId={FuelId}, SellerId={SellerId}, Count={Count}, TotalSum={TotalSum}, SaleDate={SaleDate}",
                fuelSale.FuelId, fuelSale.SellerId, fuelSale.Count, fuelSale.TotalSum, fuelSale.SaleDate);

            try
            {
                _context.FuelSales.Add(fuelSale);
                _context.SaveChanges();
                _logger.LogInformation("Продажа топлива успешно сохранена, Id={Id}", fuelSale.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании продажи топлива");
                throw;
            }
        }
    }
}