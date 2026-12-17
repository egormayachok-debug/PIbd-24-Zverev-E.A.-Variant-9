using Microsoft.Extensions.Logging;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Reports
{
    public class DictionaryReport
    {
        private readonly IFuelRepository _fuelRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly ILogger<DictionaryReport> _logger;

        public DictionaryReport(
            IFuelRepository fuelRepository,
            ISellerRepository sellerRepository,
            ISupplierRepository supplierRepository,
            ILogger<DictionaryReport> logger)
        {
            _fuelRepository = fuelRepository ?? throw new ArgumentNullException(nameof(fuelRepository));
            _sellerRepository = sellerRepository ?? throw new ArgumentNullException(nameof(sellerRepository));
            _supplierRepository = supplierRepository ?? throw new ArgumentNullException(nameof(supplierRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Stream CreateReport(AbstractReportBuilder builder, IEnumerable<string> selectedDictionaries)
        {
            var selected = selectedDictionaries?.ToList() ?? new List<string>();
            _logger.LogInformation(
                "Формирование отчёта по справочникам. Выбрано: {Selected}",
                selected.Count > 0 ? string.Join(", ", selected) : "ничего");

            if (selected.Count == 0)
                throw new InvalidOperationException("Не выбран ни один справочник для отчёта.");

            try
            {
                builder
                    .AddHeader("Справочники АЗС")
                    .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                if (selected.Contains("Топливо"))
                {

                    var fuels = _fuelRepository.ReadFuels()
                        .OrderBy(f => f.Name)
                        .Select(f => new[]
                        {
                            f.Id.ToString(),
                            f.FuelType.ToString(),
                            f.Name,
                            f.Price.ToString("F2"),
                            f.Description
                        })
                        .ToList();

                    var data = new List<string[]> { new[] { "Id", "Тип", "Наименование", "Цена (руб./л)", "Описание" } };
                    data.AddRange(fuels);

                    builder
                        .AddHeader("Справочник: Топливо")
                        .AddTable(new[] { 30, 80, 150, 100, 200 }, data)
                        .AddParagraph($"Всего видов топлива: {fuels.Count}");
                }

                if (selected.Contains("Продавцы"))
                {
                    var sellers = _sellerRepository.ReadSellers()
                        .OrderBy(s => s.LastName)
                        .ThenBy(s => s.FirstName)
                        .Select(s => new[]
                        {
                            s.Id.ToString(),
                            s.LastName,
                            s.FirstName,
                            s.SellerPost.ToString()
                        })
                        .ToList();

                    var data = new List<string[]> { new[] { "Id", "Фамилия", "Имя", "Должность" } };
                    data.AddRange(sellers);

                    builder
                        .AddHeader("Справочник: Продавцы")
                        .AddTable(new[] { 30, 150, 150, 120 }, data)
                        .AddParagraph($"Всего продавцов: {sellers.Count}");
                }

                if (selected.Contains("Поставщики"))
                {
                    var suppliers = _supplierRepository.ReadSuppliers()
                        .OrderBy(s => s.Name)
                        .Select(s => new[]
                        {
                            s.Id.ToString(),
                            s.Name,
                            s.Address
                        })
                        .ToList();

                    var data = new List<string[]> { new[] { "Id", "Наименование", "Адрес" } };
                    data.AddRange(suppliers);

                    builder
                        .AddHeader("Справочник: Поставщики")
                        .AddTable(new[] { 30, 200, 250 }, data)
                        .AddParagraph($"Всего поставщиков: {suppliers.Count}");
                }

                _logger.LogInformation("Отчёт по справочникам успешно сформирован");
                return builder.GetStream();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчёта по справочникам");
                throw;
            }
        }
    }
}