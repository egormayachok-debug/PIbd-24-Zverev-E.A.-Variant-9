using Microsoft.Extensions.Logging;

namespace ProjectGasStation.Reports
{
    public class FuelSupplyReport
    {
        private readonly IFuelSupplyRepository _fuelSupplyRepository;
        private readonly ILogger<FuelSupplyReport> _logger;

        public FuelSupplyReport(IFuelSupplyRepository fuelSupplyRepository, ILogger<FuelSupplyReport> logger)
        {
            _fuelSupplyRepository = fuelSupplyRepository ?? throw new ArgumentNullException(nameof(fuelSupplyRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Stream CreateReport(
            AbstractReportBuilder builder,
            DateTime date,
            List<int> selectedFuelIds)
        {
            var fuelIds = selectedFuelIds ?? new List<int>();
            _logger.LogInformation(
                "Формирование отчёта по поставкам топлива на дату {Date}. Выбрано видов топлива: {FuelCount}",
                date, fuelIds.Count);

            if (fuelIds.Count == 0)
                throw new InvalidOperationException("Не выбран ни один вид топлива для отчёта.");

            try
            {
                // Границы дня в UTC
                var dayStart = date.Date.ToUniversalTime();
                var dayEnd = date.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

                var supplies = _fuelSupplyRepository
                    .ReadFuelSupplies(dayStart, dayEnd)
                    .Where(s => s.FuelSupplyItems.Any(item => fuelIds.Contains(item.FuelId)))
                    .ToList();

                builder
                    .AddHeader("Отчёт по поставкам топлива")
                    .AddParagraph($"Дата: {date:dd.MM.yyyy}");

                int totalLiters = 0;
                decimal totalAmount = 0;

                foreach (var supply in supplies)
                {
                    string supplierName = supply.Supplier?.Name ?? $"Поставщик #{supply.SupplierId}";
                    string supplierAddress = string.IsNullOrWhiteSpace(supply.Supplier?.Address)
                        ? string.Empty
                        : $", {supply.Supplier.Address}";

                    builder.AddParagraph(
                        $"Поставка №{supply.Id} от {supply.DateReceipt.ToLocalTime():dd.MM.yyyy HH:mm} — {supplierName}{supplierAddress}");

                    var itemsData = new List<string[]>
                    {
                        new[] { "№", "Вид топлива", "Объем (л)", "Цена закупки (руб./л)", "Стоимость (руб.)" }
                    };

                    int itemIndex = 1;
                    decimal supplyAmount = 0;

                    foreach (var item in supply.FuelSupplyItems.Where(i => fuelIds.Contains(i.FuelId)))
                    {
                        decimal itemCost = item.Count * item.PurchasePrice;
                        itemsData.Add(new[]
                        {
                            itemIndex++.ToString(),
                            item.Fuel?.Name ?? $"Топливо #{item.FuelId}",
                            item.Count.ToString(),
                            item.PurchasePrice.ToString("F2"),
                            itemCost.ToString("F2")
                        });

                        supplyAmount += itemCost;
                        totalLiters += item.Count;
                    }

                    totalAmount += supplyAmount;

                    builder
                        .AddTable(new[] { 35, 160, 80, 120, 110 }, itemsData)
                        .AddParagraph($"Итого по поставке №{supply.Id}: {supplyAmount:F2} руб.");
                }

                // LINQ: распределение по видам топлива
                var chartData = supplies
                    .SelectMany(s => s.FuelSupplyItems.Where(i => fuelIds.Contains(i.FuelId)))
                    .GroupBy(i => i.Fuel?.Name ?? $"Топливо #{i.FuelId}")
                    .ToDictionary(g => g.Key, g => (double)g.Sum(x => x.Count));

                return builder
                    .AddParagraph($"Общий итог за дату: поставлено {totalLiters} л на сумму {totalAmount:F2} руб.")
                    .AddPieChart("Распределение поставок по видам топлива (л)", chartData)
                    .GetStream();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчёта по поставкам топлива на дату {Date}", date);
                throw;
            }
        }
    }
}