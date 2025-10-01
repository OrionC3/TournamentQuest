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
            t.Categories = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
            //ViewData["Categories"] = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
            return View(t);
        }

        [HttpPost]
        public IActionResult Add([FromForm] TournamentFormDto t, string[] CategoryIds)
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

            _tournamentService.Add(tournament);


            return RedirectToAction("Index", "Home");
        }
    }
}
