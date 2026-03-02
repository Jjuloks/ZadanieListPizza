using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ContosoPizza.Services;
namespace ContosoPizza.Pages;
using ContosoPizza.Models;

    public class AddPizzaModel : PageModel
    {
        private readonly PizzaService _service;
        [BindProperty]
        public Pizza NewPizza { get;set; } = default!;

        public AddPizzaModel(PizzaService service)
    {
        _service = service;
    }
  
    public IActionResult OnPost()
    {
        if(!ModelState.IsValid || NewPizza == null)
        {
            return Page();
        }
        _service.AddPizza(NewPizza);
        return RedirectToPage("PizzaList");
    }
    
    }

