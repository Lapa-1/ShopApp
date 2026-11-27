using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Repositories;
using ShopApp.Data.Repositories;
using ShopApp.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ShopApp.WinForms;

internal static class Program
{
    public static IServiceProvider? ServiceProvider { get; private set; }

    [STAThread]
    static void Main()
    {

        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);
        using var provider = services.BuildServiceProvider();
        ServiceProvider = provider;

        var loginForm = provider.GetRequiredService<FormLogin>();
        Application.Run(loginForm);

    }

    private static void ConfigureServices(IServiceCollection services)
    {
        string connectionString = "Host=localhost;Port=5432;Database=shop3;Username=postgres;Password=1;";
        services.AddSingleton(connectionString);
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<UserService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ProductService>();
        services.AddTransient<FormLogin>();
        services.AddTransient<FormRegister>();
        services.AddTransient<FormMain>();
        services.AddTransient<FormProducts>();
        services.AddTransient<FormProductEdit>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<OrderService>();
        services.AddTransient<FormStatusSelect>();
        services.AddTransient<FormUsers>();
        services.AddTransient<FormSelectRole>();
        services.AddTransient<FormRoles>();
        services.AddTransient<FormReports>();
        services.AddTransient<FormLogs>();
        services.AddTransient<FormOrders>();
        services.AddTransient<FormOrderCreate>();
    }
}