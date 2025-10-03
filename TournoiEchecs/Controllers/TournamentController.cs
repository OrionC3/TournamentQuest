using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournoiEchecs.BLL.Exceptions.Tournament;
using TournoiEchecs.BLL.Services;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;
using TournoiEchecs.Extensions;
using TournoiEchecs.Mappers;
using TournoiEchecs.Models.Categories;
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

        public IActionResult Index()
        {
            List<Tournament> tournaments = _tournamentService.GetAll();
            List<TournamentIndexDto> dtos = tournaments
            .Select(tournament => tournament
            .ToTournamentIndexDto())
            .ToList();
            return View(dtos);
        }

        [HttpGet("tournament/details/{id}")]
        public IActionResult Details([FromRoute] int id)
        {
            TournamentDetailsDto tournament = _tournamentService.GetById(id).ToTournamentDetailsDto();
            return View(tournament);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            TournamentFormDto t = new();
            t.RegistrationEndDate = DateTime.UtcNow;
            t.Categories = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
            return View(t);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Add([FromForm] TournamentFormDto t)
        {
            if (!ModelState.IsValid)
            {
                t.Categories = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
                ViewData["Categories"] = _categoryService.GetAll().Select(c => c.ToCategoryDto()).ToList();
                return View(t);
            }
            try
            {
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
            catch (TournamentException ex)
            {
                if (ex is TournamentPlayersNumberExeption)
                {
                    ModelState.AddModelError("MinPlayers", ex.Message);
                    ModelState.AddModelError("MaxPlayers", ex.Message);
                }
                if (ex is TournamentEloException)
                {
                    ModelState.AddModelError("MinElo", ex.Message);
                    ModelState.AddModelError("MaxElo", ex.Message);
                }
                if (ex is TournamentRegistrationDateException)
                {
                    ModelState.AddModelError("RegistrationEndDate", ex.Message);
                }
            }
            return View(t);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Delete([FromRoute] int id)
        {
            _tournamentService.Delete(id);
            return RedirectToAction("Index", "Tournament");
        }

        [HttpGet("tournament/register/{id}")]
        public IActionResult Register([FromRoute] int id)
        {
            try
            {
                _tournamentService.Register(User.IsConnected() ? User.GetId() : null, id);
                List<string> message = new()
                {
                    "You have been registered for the ",
                    _tournamentService.GetById(id).Name,
                    " tournament."
                };
                return View("RegistrationSuccess", message);
            }
            catch (TournamentException ex)
            {
                return View("RegistrationError", ex.Message);
            }
        }

        [HttpGet("tournament/unregister/{id}")]
        public IActionResult UnRegister([FromRoute] int id)
        {
            try
            {
                _tournamentService.Unregister(User.IsConnected() ? User.GetId() : null, id);
                List<string> message = new()
                {
                    "You have been removed from the ",
                    _tournamentService.GetById(id).Name,
                    " tournament."
                };
                return View("RegistrationSuccess", message);
            }
            catch (TournamentException ex)
            {
                return View("RegistrationError", ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("tournament/start/{id}")]
        public IActionResult Start([FromRoute] int id)
        {
            _tournamentService.Start(id);
            return RedirectToAction("Index", "Tournament");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("tournament/nextRound/{id}")]
        public IActionResult NextRound([FromRoute] int id)
        {
            _tournamentService.NextRound(id);
            return RedirectToAction("Index", "Tournament");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("tournament/editScore/{encounterId}")]
        public IActionResult EditScore([FromRoute] int encounterId, [FromForm] WinnerValues winner)
        {
            if (!ModelState.IsValid)
            {
                //redirect to encounter details with an error
            }
            _tournamentService.EditEncounterResult(encounterId, (byte)winner);
            return RedirectToAction("Index", "Tournament");
        }

    }
}
