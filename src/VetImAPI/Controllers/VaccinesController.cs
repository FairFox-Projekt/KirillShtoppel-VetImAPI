using Microsoft.AspNetCore.Mvc;
using VetImAPI.Dtos;
using VetImAPI.Services;

namespace VetImAPI.Controllers;

/// <summary>Вакцины</summary>
[ApiController]
[Route("api/vaccines")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class VaccinesController : ControllerBase
{
    private readonly IVaccineService _service;

    public VaccinesController(IVaccineService service)
    {
        _service = service;
    }

    /// <summary>Список всех вакцин</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<VaccineResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    /// <summary>Вакцина по id</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VaccineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await _service.GetByIdAsync(id, ct));

    /// <summary>Добавить вакцину</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(VaccineResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(VaccineRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменить вакцину</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(VaccineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, VaccineRequest request, CancellationToken ct) =>
        Ok(await _service.UpdateAsync(id, request, ct));

    /// <summary>Удалить вакцину (Только если с ней нет прививок)</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
