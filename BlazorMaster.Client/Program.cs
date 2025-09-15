using BlazorMaster.Client.Servicio;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace BlazorMaster.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");
            var url = "https://localhost:7271";

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(url) });

            //builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            builder.Services.AddScoped<IProductoService, ProductoService>();
            builder.Services.AddScoped<IVentaService, VentaService>();

            await builder.Build().RunAsync();
        }
    }
}
