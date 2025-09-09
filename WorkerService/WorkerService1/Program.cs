using ClientServiceApp;
using Microsoft.EntityFrameworkCore;
using WorkerService1.Data;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {

        services.AddHttpClient();

        services.AddDbContext<ClientDbContext>(options =>
            options.UseSqlServer(hostContext.Configuration.GetConnectionString("varsayýlan")));

        services.AddHostedService<Worker>();
    })
    .Build();


await host.RunAsync();
