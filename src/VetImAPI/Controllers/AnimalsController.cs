using Microsoft.AspNetCore.Mvc;
using VetImAPI.Dtos;
using VetImAPI.Services;

namespace VetImAPI.Controllers;

/// <summary>Животные</summary>
[ApiController]
[Route("api/animals")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class AnimalsController : ControllerBase
{
    private readonly IAnimalService _service;

    public AnimalsController(IAnimalService service)
    {
        _service = service;
    }

    /// <summary>Список животных</summary>
    /// <param name="ownerId">Id владельца (необязательно)</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<AnimalResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] int? ownerId, CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ownerId, ct));

    /// <summary>Животное по id</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AnimalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await _service.GetByIdAsync(id, ct));

    /// <summary>Добавить животное</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AnimalResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(AnimalRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменить животное</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AnimalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, AnimalRequest request, CancellationToken ct) =>
        Ok(await _service.UpdateAsync(id, request, ct));

    /// <summary>Удалить животное (вместе с его прививками)</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
