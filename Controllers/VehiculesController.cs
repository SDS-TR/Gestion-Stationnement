using Microsoft.AspNetCore.Mvc;
using GestionStationnement.DTOs;
using GestionStationnement.Models;
using GestionStationnement.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace GestionStationnement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculesController : ControllerBase
    {
        private readonly IVehiculeRepository _vehiculeRepository;

        public VehiculesController(IVehiculeRepository vehiculeRepository)
        {
            _vehiculeRepository = vehiculeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehiculeDto>>> GetAll()
        {
            var vehicules = await _vehiculeRepository.GetAllAsync();
            var vehiculesDto = vehicules.Select(v => new VehiculeDto
            {
                VehiculeId = v.VehiculeId,
                Marque = v.Marque,
                Modele = v.Modele,
                Couleur = v.Couleur,
                Description = v.Description
            });
            return Ok(vehiculesDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VehiculeDto>> GetById(int id)
        {
            var vehicule = await _vehiculeRepository.GetByIdAsync(id);
            if (vehicule == null)
                return NotFound();

            var vehiculeDto = new VehiculeDto
            {
                VehiculeId = vehicule.VehiculeId,
                Marque = vehicule.Marque,
                Modele = vehicule.Modele,
                Couleur = vehicule.Couleur,
                Description = vehicule.Description
            };

            return Ok(vehiculeDto);
        }

        [HttpPost]
        public async Task<ActionResult<VehiculeDto>> Create([FromBody] CreateVehiculeDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var vehicule = new Vehicule
            {
                Marque = createDto.Marque,
                Modele = createDto.Modele,
                Couleur = createDto.Couleur,
                Description = createDto.Description
            };

            var createdVehicule = await _vehiculeRepository.CreateAsync(vehicule);

            var vehiculeDto = new VehiculeDto
            {
                VehiculeId = createdVehicule.VehiculeId,
                Marque = createdVehicule.Marque,
                Modele = createdVehicule.Modele,
                Couleur = createdVehicule.Couleur,
                Description = createdVehicule.Description
            };

            return CreatedAtAction(nameof(GetById), new { id = vehiculeDto.VehiculeId }, vehiculeDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<VehiculeDto>> Update(int id, [FromBody] CreateVehiculeDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _vehiculeRepository.ExistsAsync(id))
                return NotFound();

            var vehicule = new Vehicule
            {
                Marque = updateDto.Marque,
                Modele = updateDto.Modele,
                Couleur = updateDto.Couleur,
                Description = updateDto.Description
            };

            var updatedVehicule = await _vehiculeRepository.UpdateAsync(id, vehicule);
            if (updatedVehicule == null)
                return NotFound();

            var vehiculeDto = new VehiculeDto
            {
                VehiculeId = updatedVehicule.VehiculeId,
                Marque = updatedVehicule.Marque,
                Modele = updatedVehicule.Modele,
                Couleur = updatedVehicule.Couleur,
                Description = updatedVehicule.Description
            };

            return Ok(vehiculeDto);
        }
    }
}
