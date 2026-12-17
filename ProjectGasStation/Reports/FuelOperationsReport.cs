using Microsoft.Extensions.Logging;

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

        public Stream CreateReport(AbstractReportBuilder builder, DateTime dateFrom, DateTime dateTo, int? fuelId = null)
        {
            _logger.LogInformation(
                "Формирование отчёта по операциям с топливом за период с {DateFrom} по {DateTo}, fuelId={FuelId}",
                dateFrom, dateTo, fuelId);

            try
            {
                var fuels = _fuelRepository.ReadFuels().ToDictionary(f => f.Id, f => f);

                var sales = _fuelSaleRepository.ReadFuelSales(dateFrom, dateTo, fuelId);
                var supplies = _fuelSupplyRepository.ReadFuelSupplies(dateFrom, dateTo);


                if (fuelId.HasValue)
                {
                    supplies = supplies.Where(s => s.FuelSupplyItems.Any(i => i.FuelId == fuelId.Value)).ToList();
                }

                var salesByFuel = sales
                    .GroupBy(s => s.FuelId)
                    .Select(g => new
                    {
                        FuelId = g.Key,
                        Count = g.Sum(x => x.Count),
                        Sum = g.Sum(x => x.TotalSum)
                    })
                    .ToDictionary(x => x.FuelId);

                var suppliesByFuel = supplies
                    .SelectMany(s => s.FuelSupplyItems)
                    .Where(i => !fuelId.HasValue || i.FuelId == fuelId.Value)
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
                foreach (var id in allFuelIds)
                {
                    var fuelName = fuels.TryGetValue(id, out var fuel) ? fuel.Name : $"Топливо #{id}";

                    salesByFuel.TryGetValue(id, out var sale);
                    suppliesByFuel.TryGetValue(id, out var supply);

                    int soldCount = sale?.Count ?? 0;
                    decimal soldSum = sale?.Sum ?? 0;
                    int suppliedCount = supply?.Count ?? 0;
                    decimal suppliedSum = supply?.Sum ?? 0;

                    tableData.Add(new[]
                    {
                        rowNumber++.ToString(),
                        fuelName,
                        soldCount.ToString(),
                        soldSum.ToString("F2"),
                        suppliedCount.ToString(),
                        suppliedSum.ToString("F2"),
                        (soldSum - suppliedSum).ToString("F2")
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

                string fuelLabel = fuelId.HasValue && fuels.TryGetValue(fuelId.Value, out var selectedFuel)
                    ? selectedFuel.Name
                    : "все виды топлива";

                builder
                    .AddHeader("Отчёт по операциям с топливом")
                    .AddParagraph($"Период: с {dateFrom.ToLocalTime():dd.MM.yyyy} по {dateTo.ToLocalTime():dd.MM.yyyy}")
                    .AddParagraph($"Вид топлива: {fuelLabel}");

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