using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectGasStation;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;
using ProjectGasStation.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using ProjectGasStation.Repositories;
using Microsoft.Extensions.Configuration.Json;




internal static class Program
{
    
    [STAThread]
    static void Main()
    {
        
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(CreateContainer().Resolve<FormGasStation>());
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        var loggerFactory = CreateLoggerFactory();

        container.AddExtension(new LoggingExtension(loggerFactory));

        container.RegisterType<DataContext>(new TransientLifetimeManager());

        container.RegisterType<IFuelRepository, FuelRepository>(new TransientLifetimeManager());
        container.RegisterType<ISellerRepository, SellerRepository>(new TransientLifetimeManager());
        container.RegisterType<ISupplierRepository, SupplierRepository>(new TransientLifetimeManager());
        container.RegisterType<ISaleRepository, SaleRepository>(new TransientLifetimeManager());
        container.RegisterType<IFuelSupplyRepository, FuelSupplyRepository>(new TransientLifetimeManager());
        container.RegisterType<IFuelSaleRepository, FuelSaleRepository>(new TransientLifetimeManager());


        return container;
    }

    private static LoggerFactory CreateLoggerFactory()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(logger);

        return loggerFactory;
    }

}