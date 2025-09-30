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

        public TournamentController(TournamentService tournamentService)
        {
            _tournamentService = tournamentService;
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add([FromForm] TournamentFormDto t)
        {
            if (!ModelState.IsValid)
            {
                throw new Exception("Invalid form");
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
