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
                "Формирование отчёта-диаграммы по поставкам топлива на дату {Date}. Выбрано видов топлива: {FuelCount}",
                date, fuelIds.Count);

            if (fuelIds.Count == 0)
                throw new InvalidOperationException("Не выбран ни один вид топлива для отчёта.");

            try
            {
                var dayStart = date.Date.ToUniversalTime();
                var dayEnd = date.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

                var supplies = _fuelSupplyRepository
                    .ReadFuelSupplies(dayStart, dayEnd)
                    .Where(s => s.FuelSupplyItems.Any(item => fuelIds.Contains(item.FuelId)))
                    .ToList();

                // LINQ: распределение объёмов поставок по видам топлива
                var chartData = supplies
                    .SelectMany(s => s.FuelSupplyItems.Where(i => fuelIds.Contains(i.FuelId)))
                    .GroupBy(i => i.Fuel?.Name ?? $"Топливо #{i.FuelId}")
                    .ToDictionary(g => g.Key, g => (double)g.Sum(x => x.Count));

                var totalLiters = chartData.Values.Sum();
                var totalAmount = supplies
                    .SelectMany(s => s.FuelSupplyItems.Where(i => fuelIds.Contains(i.FuelId)))
                    .Sum(i => i.Count * i.PurchasePrice);

                builder
                    .AddHeader("Отчёт по поставкам топлива")
                    .AddParagraph($"Дата: {date:dd.MM.yyyy}")
                    .AddParagraph($"Поставок за дату: {supplies.Count}, объём: {totalLiters:F0} л, сумма: {totalAmount:F2} руб.");

                if (chartData.Count == 0)
                {
                    builder.AddParagraph("За выбранную дату поставок по выбранным видам топлива нет.");
                }
                else
                {
                    builder.AddPieChart("Распределение поставок по видам топлива (л)", chartData);
                }

                _logger.LogInformation(
                    "Отчёт-диаграмма по поставкам успешно сформирован. Видов топлива на диаграмме: {Count}",
                    chartData.Count);

                return builder.GetStream();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчёта-диаграммы по поставкам на дату {Date}", date);
                throw;
            }
        }
    }
}