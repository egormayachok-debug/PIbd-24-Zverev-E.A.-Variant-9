using Microsoft.Extensions.Logging;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Reports
{
    public class FuelOperationsReport
    {
        private readonly IFuelRepository _fuelRepository;
        private readonly IFuelSaleRepository _fuelSaleRepository;
        private readonly IFuelSupplyRepository _fuelSupplyRepository;
        private readonly ILogger<FuelOperationsReport> _logger;

        public FuelOperationsReport(
            IFuelRepository fuelRepository,
            IFuelSaleRepository fuelSaleRepository,
            IFuelSupplyRepository fuelSupplyRepository,
            ILogger<FuelOperationsReport> logger)
        {
            _fuelRepository = fuelRepository ?? throw new ArgumentNullException(nameof(fuelRepository));
            _fuelSaleRepository = fuelSaleRepository ?? throw new ArgumentNullException(nameof(fuelSaleRepository));
            _fuelSupplyRepository = fuelSupplyRepository ?? throw new ArgumentNullException(nameof(fuelSupplyRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Stream CreateReport(AbstractReportBuilder builder, DateTime dateFrom, DateTime dateTo)
        {
            _logger.LogInformation(
                "Формирование отчёта по операциям с топливом за период с {DateFrom} по {DateTo}",
                dateFrom, dateTo);

            try
            {
                var fuels = _fuelRepository.ReadFuels().ToDictionary(f => f.Id, f => f);

                // LINQ: продажи, сгруппированные по топливу
                var salesByFuel = _fuelSaleRepository
                    .ReadFuelSales(dateFrom, dateTo)
                    .GroupBy(s => s.FuelId)
                    .Select(g => new
                    {
                        FuelId = g.Key,
                        Count = g.Sum(x => x.Count),
                        Sum = g.Sum(x => x.TotalSum)
                    })
                    .ToDictionary(x => x.FuelId);

                // LINQ: поставки, сгруппированные по топливу
                var suppliesByFuel = _fuelSupplyRepository
                    .ReadFuelSupplies(dateFrom, dateTo)
                    .SelectMany(s => s.FuelSupplyItems)
                    .GroupBy(i => i.FuelId)
                    .Select(g => new
                    {
                        FuelId = g.Key,
                        Count = g.Sum(x => x.Count),
                        Sum = g.Sum(x => x.Count * x.PurchasePrice)
                    })
                    .ToDictionary(x => x.FuelId);

                
                var allFuelIds = salesByFuel.Keys
                    .Union(suppliesByFuel.Keys)
                    .OrderBy(id => fuels.TryGetValue(id, out var f) ? f.Name : $"#{id}")
                    .ToList();

                var tableData = new List<string[]>
                {
                    new[] { "№", "Вид топлива", "Продано (л)", "Сумма продаж (руб.)", "Поставлено (л)", "Сумма закупки (руб.)", "Прибыль (руб.)" }
                };

                int rowNumber = 1;
                foreach (var fuelId in allFuelIds)
                {
                    var fuelName = fuels.TryGetValue(fuelId, out var fuel) ? fuel.Name : $"Топливо #{fuelId}";

                    salesByFuel.TryGetValue(fuelId, out var sale);
                    suppliesByFuel.TryGetValue(fuelId, out var supply);

                    int soldCount = sale?.Count ?? 0;
                    decimal soldSum = sale?.Sum ?? 0;
                    int suppliedCount = supply?.Count ?? 0;
                    decimal suppliedSum = supply?.Sum ?? 0;
                    decimal profit = soldSum - suppliedSum;

                    tableData.Add(new[]
                    {
                        rowNumber++.ToString(),
                        fuelName,
                        soldCount.ToString(),
                        soldSum.ToString("F2"),
                        suppliedCount.ToString(),
                        suppliedSum.ToString("F2"),
                        profit.ToString("F2")
                    });
                }

                
                var totalRow = new[]
                {
                    string.Empty,
                    "ИТОГО",
                    allFuelIds.Sum(id => salesByFuel.TryGetValue(id, out var s) ? s.Count : 0).ToString(),
                    allFuelIds.Sum(id => salesByFuel.TryGetValue(id, out var s) ? s.Sum : 0).ToString("F2"),
                    allFuelIds.Sum(id => suppliesByFuel.TryGetValue(id, out var s) ? s.Count : 0).ToString(),
                    allFuelIds.Sum(id => suppliesByFuel.TryGetValue(id, out var s) ? s.Sum : 0).ToString("F2"),
                    allFuelIds.Sum(id =>
                        (salesByFuel.TryGetValue(id, out var s) ? s.Sum : 0) -
                        (suppliesByFuel.TryGetValue(id, out var p) ? p.Sum : 0)).ToString("F2")
                };
                tableData.Add(totalRow);

                builder
                    .AddHeader("Отчёт по операциям с топливом")
                    .AddParagraph($"Период: с {dateFrom.ToLocalTime():dd.MM.yyyy} по {dateTo.ToLocalTime():dd.MM.yyyy}")
                    .AddParagraph($"Видов топлива в отчёте: {allFuelIds.Count}");

                
                if (builder is ExcelReportBuilder excelBuilder)
                {
                    excelBuilder.AddTable(
                        new[] { 30, 150, 90, 130, 100, 140, 120 },
                        tableData,
                        hasTotalRow: true);
                }
                else
                {
                    builder.AddTable(new[] { 30, 150, 90, 130, 100, 140, 120 }, tableData);
                }

                _logger.LogInformation("Отчёт по операциям с топливом успешно сформирован. Строк: {Count}", tableData.Count);
                return builder.GetStream();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчёта по операциям с топливом");
                throw;
            }
        }
    }
}