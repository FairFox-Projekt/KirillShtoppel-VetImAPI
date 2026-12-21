using Microsoft.AspNetCore.Mvc;
using VetImAPI.Dtos;
using VetImAPI.Services;

namespace VetImAPI.Controllers;

/// <summary>Прививки</summary>
[ApiController]
[Route("api/vaccinations")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class VaccinationsController : ControllerBase
{
    private readonly IVaccinationService _service;

    public VaccinationsController(IVaccinationService service)
    {
        _service = service;
    }

    /// <summary>Список прививок</summary>
    /// <param name="animalId">Id животного (необязательно)</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<VaccinationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] int? animalId, CancellationToken ct) =>
        Ok(await _service.GetAllAsync(animalId, ct));

    /// <summary>Просроченные прививки</summary>
    [HttpGet("overdue")]
    [ProducesResponseType(typeof(List<VaccinationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverdue(CancellationToken ct) =>
        Ok(await _service.GetOverdueAsync(ct));

    /// <summary>Прививка по id</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VaccinationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await _service.GetByIdAsync(id, ct));

    /// <summary>Записать прививку</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(VaccinationResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(VaccinationRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменить прививку</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(VaccinationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, VaccinationRequest request, CancellationToken ct) =>
        Ok(await _service.UpdateAsync(id, request, ct));

    /// <summary>Удалить прививку</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
