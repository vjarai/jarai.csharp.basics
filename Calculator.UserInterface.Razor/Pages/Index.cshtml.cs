using System.ComponentModel.DataAnnotations;
using Jarai.CSharp.Calculator.Logic.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Jarai.CSharp.Calculator.UserInterface.RazorPage.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ICalculationService _calculationService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger, ICalculationService calculationService)
        {
            _logger = logger;
            _calculationService = calculationService;
        }

        [BindProperty, BindRequired, Required(ErrorMessage = "Bitte geben Sie die erste ganze Zahl ein.")]
        public int? Zahl1 { get; set; } = 100;

        [BindProperty, BindRequired, Required(ErrorMessage = "Bitte geben Sie die zweite ganze Zahl ein.")]
        public int? Zahl2 { get; set; } = 200;

        [BindProperty, BindRequired, Required(ErrorMessage = "Bitte wählen Sie eine Operation.")]
        public string? Operation { get; set; } = "+";

        public string Result { get; set; } = String.Empty;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Operation is not ("+" or "-" or "*" or "/"))
            {
                ModelState.AddModelError(nameof(Operation), "Bitte wählen Sie eine gültige Operation.");
            }

            if (Operation == "/" && Zahl2 == 0)
            {
                ModelState.AddModelError(nameof(Zahl2), "Division durch 0 ist nicht möglich.");
            }

            if (!ModelState.IsValid || !Zahl1.HasValue || !Zahl2.HasValue)
            {
                return;
            }

            double ergebnis = Operation switch
            {
                "+" => _calculationService.Add(Zahl1.Value, Zahl2.Value),
                "-" => _calculationService.Subtract(Zahl1.Value, Zahl2.Value),
                "*" => _calculationService.Multiply(Zahl1.Value, Zahl2.Value),
                "/" => _calculationService.Divide(Zahl1.Value, Zahl2.Value),
                _ => throw new InvalidOperationException("Ungültige Operation nach der Validierung.")
            };

            Result = $"{Zahl1} {Operation} {Zahl2} = {ergebnis}";
        }
    }
}
