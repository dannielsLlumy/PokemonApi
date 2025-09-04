using Microsoft.AspNetCore.Mvc;
using PokeMVC.Models;
using PokeMVC.Services;

namespace PokeMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly PokeApiService _poke;

        public HomeController(PokeApiService poke)
        {
            _poke = poke;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
        {
            var model = await _poke.GetPokemonPageAsync(page, pageSize);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Abilities(string name)
        {
            var data = await _poke.GetAbilitiesAsync(name);
            return PartialView("_AbilitiesPartial", data);
        }

        [HttpGet]
        public async Task<IActionResult> Forms(string name)
        {
            var data = await _poke.GetFormsAsync(name);
            return PartialView("_FormsPartial", data);
        }

        [HttpGet]
        public async Task<IActionResult> Habitat(string name)
        {
            var data = await _poke.GetHabitatAsync(name);
            return PartialView("_HabitatsPartial", data);
        }

        [HttpGet]
        public async Task<IActionResult> Characteristics(int id, string name)
        {
            var data = await _poke.GetCharacteristicAsync(id, name);
            return PartialView("_CharacteristicsPartial", data);
        }
    }
}
