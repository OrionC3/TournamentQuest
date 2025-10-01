using Microsoft.AspNetCore.Mvc;
using TournoiEchecs.BLL.Services;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;
using TournoiEchecs.Mappers;
using TournoiEchecs.Models.Tournaments;

namespace TournoiEchecs.Controllers
{
    public class TournamentController : Controller
    {
        private TournamentService _tournamentService;
        private CategoryService _categoryService;

        public TournamentController(TournamentService tournamentService, CategoryService categoryService)
        {
            _tournamentService = tournamentService;
            _categoryService = categoryService;
        }

        public IActionResult Add()
        {
            TournamentFormDto t = new();
            t.RegistrationEndDate = DateTime.UtcNow;
            t.Categories = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
            return View(t);
        }

        [HttpPost]
        public IActionResult Add([FromForm] TournamentFormDto t)
        {
            if (!ModelState.IsValid)
            {
                t.Categories = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
                ViewData["Categories"] = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
                return View(t);
            }
            Tournament tournament = t.ToTournament();

            tournament.RegisteredNumber = 0;
            tournament.Status = StatusEnum.WaitingPlayers;
            tournament.CreatedDate = DateTime.Now;
            tournament.UpdateDate = tournament.CreatedDate;

            List<CategoryDto> categoriesDto = t.Categories.Where(c => c.IsSelected).ToList();

            tournament.Categories = categoriesDto.Select(c => c.ToCategory()).ToList();

            _tournamentService.Add(tournament);


            return RedirectToAction("Index", "Home");
        }
    }
}
