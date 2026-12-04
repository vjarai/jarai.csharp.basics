using Jarai.CSharp.Calculator.Logic.Model;

namespace Jarai.CSharp.Calculator.UserInterface.RazorPage
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages().AddMvcOptions(options =>
            {
                options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(name => $"Bitte geben Sie {name} an.");
                options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, name) => $"Der Wert '{value}' ist für {name} ungültig. Bitte geben Sie eine ganze Zahl ein.");
            });
            builder.Services.AddScoped<ICalculationService, CalculationService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
