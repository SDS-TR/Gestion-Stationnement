using Microsoft.AspNetCore.Mvc;
using GestionStationnement.DTOs;
using GestionStationnement.Models;
using GestionStationnement.Repositories;
using GestionStationnement.Services;

namespace GestionStationnement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IVehiculeRepository _vehiculeRepository;
        private readonly IAuditRepository _auditRepository;
        private readonly IPricingService _pricingService;
        private readonly IConfiguration _configuration;

        public SessionsController(
            ISessionRepository sessionRepository,
            IVehiculeRepository vehiculeRepository,
            IAuditRepository auditRepository,
            IPricingService pricingService,
            IConfiguration configuration)
        {
            _sessionRepository = sessionRepository;
            _vehiculeRepository = vehiculeRepository;
            _auditRepository = auditRepository;
            _pricingService = pricingService;
            _configuration = configuration;
        }

        [HttpPost("entree")]
        public async Task<ActionResult<SessionDto>> RegisterEntry([FromBody] CreateSessionDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _vehiculeRepository.ExistsAsync(createDto.VehiculeId))
                return BadRequest("Véhicule non trouvé");

            var session = new SessionStationnement
            {
                VehiculeId = createDto.VehiculeId,
                HeureEntree = DateTime.UtcNow,
                EstTerminee = false
            };

            var createdSession = await _sessionRepository.CreateAsync(session);

            var sessionDto = new SessionDto
            {
                SessionId = createdSession.SessionId,
                VehiculeId = createdSession.VehiculeId,
                HeureEntree = createdSession.HeureEntree,
                HeureSortie = createdSession.HeureSortie,
                MontantFacture = createdSession.MontantFacture,
                EstTerminee = createdSession.EstTerminee
            };

            return CreatedAtAction(nameof(GetById), new { id = sessionDto.SessionId }, sessionDto);
        }

        [HttpPut("{id}/sortie")]
        public async Task<ActionResult<SessionDto>> RegisterExit(int id)
        {
            var session = await _sessionRepository.GetByIdAsync(id);
            if (session == null)
                return NotFound();

            if (session.EstTerminee)
                return BadRequest("La session est déjà terminée");

            var heureSortie = DateTime.UtcNow;
            
            // Calculer le montant
            var tarif15Min = _configuration.GetValue<decimal>("Pricing:Tarif15Min");
            var tarifHeure = _configuration.GetValue<decimal>("Pricing:TarifHeure");
            var tarifJour = _configuration.GetValue<decimal>("Pricing:TarifJour");

            var montant = _pricingService.CalculateAmount(session.HeureEntree, heureSortie, tarif15Min, tarifHeure, tarifJour);

            session.HeureSortie = heureSortie;
            session.MontantFacture = montant;
            session.EstTerminee = true;

            var updatedSession = await _sessionRepository.UpdateAsync(id, session);

            var sessionDto = new SessionDto
            {
                SessionId = updatedSession.SessionId,
                VehiculeId = updatedSession.VehiculeId,
                HeureEntree = updatedSession.HeureEntree,
                HeureSortie = updatedSession.HeureSortie,
                MontantFacture = updatedSession.MontantFacture,
                EstTerminee = updatedSession.EstTerminee,
                Vehicule = new VehiculeDto
                {
                    VehiculeId = updatedSession.Vehicule.VehiculeId,
                    Marque = updatedSession.Vehicule.Marque,
                    Modele = updatedSession.Vehicule.Modele,
                    Couleur = updatedSession.Vehicule.Couleur,
                    Description = updatedSession.Vehicule.Description
                }
            };

            return Ok(sessionDto);
        }

        [HttpPut("{id}/modifier")]
        public async Task<ActionResult<SessionDto>> ModifySession(int id, [FromBody] ModifierSessionDto modifierDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var session = await _sessionRepository.GetByIdAsync(id);
            if (session == null)
                return NotFound();

            if (!session.EstTerminee)
                return BadRequest("Seules les sessions terminées peuvent être modifiées");

            var ancienneHeureSortie = session.HeureSortie;
            var ancienMontant = session.MontantFacture;

            // Recalculer le montant
            var tarif15Min = _configuration.GetValue<decimal>("Pricing:Tarif15Min");
            var tarifHeure = _configuration.GetValue<decimal>("Pricing:TarifHeure");
            var tarifJour = _configuration.GetValue<decimal>("Pricing:TarifJour");

            var nouveauMontant = _pricingService.CalculateAmount(session.HeureEntree, modifierDto.HeureSortie, tarif15Min, tarifHeure, tarifJour);

            // Créer les audits
            await EnregistrerAudit(id, "HeureSortie", ancienneHeureSortie?.ToString(), modifierDto.HeureSortie.ToString(), modifierDto.ModifiePar);
            await EnregistrerAudit(id, "MontantFacture", ancienMontant?.ToString(), nouveauMontant.ToString(), modifierDto.ModifiePar);

            // Mettre à jour la session
            session.HeureSortie = modifierDto.HeureSortie;
            session.MontantFacture = nouveauMontant;

            var updatedSession = await _sessionRepository.UpdateAsync(id, session);

            var sessionDto = new SessionDto
            {
                SessionId = updatedSession.SessionId,
                VehiculeId = updatedSession.VehiculeId,
                HeureEntree = updatedSession.HeureEntree,
                HeureSortie = updatedSession.HeureSortie,
                MontantFacture = updatedSession.MontantFacture,
                EstTerminee = updatedSession.EstTerminee,
                Vehicule = new VehiculeDto
                {
                    VehiculeId = updatedSession.Vehicule.VehiculeId,
                    Marque = updatedSession.Vehicule.Marque,
                    Modele = updatedSession.Vehicule.Modele,
                    Couleur = updatedSession.Vehicule.Couleur,
                    Description = updatedSession.Vehicule.Description
                }
            };

            return Ok(sessionDto);
        }

        [HttpGet("actives")]
        public async Task<ActionResult<IEnumerable<SessionDto>>> GetActiveSessions()
        {
            var sessions = await _sessionRepository.GetActiveSessionsAsync();
            var sessionsDto = sessions.Select(s => new SessionDto
            {
                SessionId = s.SessionId,
                VehiculeId = s.VehiculeId,
                HeureEntree = s.HeureEntree,
                HeureSortie = s.HeureSortie,
                MontantFacture = s.MontantFacture,
                EstTerminee = s.EstTerminee,
                Vehicule = new VehiculeDto
                {
                    VehiculeId = s.Vehicule.VehiculeId,
                    Marque = s.Vehicule.Marque,
                    Modele = s.Vehicule.Modele,
                    Couleur = s.Vehicule.Couleur,
                    Description = s.Vehicule.Description
                }
            });

            return Ok(sessionsDto);
        }

        [HttpGet("periode")]
        public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessionsByPeriod([FromQuery] DateTime dateDebut, [FromQuery] DateTime dateFin)
        {
            if (dateDebut > dateFin)
                return BadRequest("La date de début doit être antérieure à la date de fin");

            var sessions = await _sessionRepository.GetSessionsByPeriodAsync(dateDebut, dateFin);
            var sessionsDto = sessions.Select(s => new SessionDto
            {
                SessionId = s.SessionId,
                VehiculeId = s.VehiculeId,
                HeureEntree = s.HeureEntree,
                HeureSortie = s.HeureSortie,
                MontantFacture = s.MontantFacture,
                EstTerminee = s.EstTerminee,
                Vehicule = new VehiculeDto
                {
                    VehiculeId = s.Vehicule.VehiculeId,
                    Marque = s.Vehicule.Marque,
                    Modele = s.Vehicule.Modele,
                    Couleur = s.Vehicule.Couleur,
                    Description = s.Vehicule.Description
                }
            });

            return Ok(sessionsDto);
        }

        [HttpGet("{id}/audit")]
        public async Task<ActionResult<IEnumerable<AuditModification>>> GetSessionAudit(int id)
        {
            var session = await _sessionRepository.GetByIdAsync(id);
            if (session == null)
                return NotFound();

            var audits = await _auditRepository.GetBySessionIdAsync(id);
            return Ok(audits);
        }

        [HttpGet("stats")]
        public async Task<ActionResult> GetStats()
        {
            var activeCount = await _sessionRepository.GetActiveCountAsync();
            var todayRevenue = await _sessionRepository.GetTodayRevenueAsync();
            var allVehicules = await _vehiculeRepository.GetAllAsync();

            return Ok(new
            {
                sessionsActives = activeCount,
                revenusAujourdhui = todayRevenue,
                totalVehicules = allVehicules.Count()
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SessionDto>> GetById(int id)
        {
            var session = await _sessionRepository.GetByIdAsync(id);
            if (session == null)
                return NotFound();

            var sessionDto = new SessionDto
            {
                SessionId = session.SessionId,
                VehiculeId = session.VehiculeId,
                HeureEntree = session.HeureEntree,
                HeureSortie = session.HeureSortie,
                MontantFacture = session.MontantFacture,
                EstTerminee = session.EstTerminee,
                Vehicule = new VehiculeDto
                {
                    VehiculeId = session.Vehicule.VehiculeId,
                    Marque = session.Vehicule.Marque,
                    Modele = session.Vehicule.Modele,
                    Couleur = session.Vehicule.Couleur,
                    Description = session.Vehicule.Description
                }
            };

            return Ok(sessionDto);
        }

        private async Task EnregistrerAudit(int sessionId, string champModifie, string? ancienneValeur, string? nouvelleValeur, string modifiePar)
        {
            var audit = new AuditModification
            {
                SessionId = sessionId,
                ChampModifie = champModifie,
                AncienneValeur = ancienneValeur,
                NouvelleValeur = nouvelleValeur,
                ModifiePar = modifiePar,
                DateModification = DateTime.UtcNow
            };

            await _auditRepository.CreateAsync(audit);
        }
    }
}
