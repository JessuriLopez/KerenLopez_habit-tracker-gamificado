using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using HabitForge.Application.Features.Habitos;
using HabitForge.Domain.Entities;
using HabitForge.Application.Features.Habitos.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace HabitForge.API.Controllers;

[ApiController]
[Authorize(Roles = nameof(RolUsuario.Jugador) + "," + nameof(RolUsuario.GameMaster))]
[Route("api/[controller]")]
public class HabitosController : ControllerBase
{
    private readonly GestionarHabitos _gestionar;
    private readonly IValidator<CreateHabitoRequestDto> _validator;
    private readonly IValidator<UpdateHabitoRequestDto> _updateValidator;

    public HabitosController(
    GestionarHabitos gestionar,
    IValidator<CreateHabitoRequestDto> validator,
    IValidator<UpdateHabitoRequestDto> updateValidator)
    {
        _gestionar = gestionar;
        _validator = validator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetHabitos()
    {
        return Ok(await _gestionar.ListarAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHabitoById(int id)
    {
        var response = await _gestionar.ConsultarAsync(id);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    [Authorize(Roles = nameof(RolUsuario.GameMaster))]
    public async Task<IActionResult> CrearHabito(
        [FromBody] CreateHabitoRequestDto request)
    {
        var validationResult = await _validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _gestionar.CrearAsync(request);

        return CreatedAtAction(
            nameof(GetHabitoById),
            new { id = response.Id },
            response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = nameof(RolUsuario.GameMaster))]
    public async Task<IActionResult> ActualizarHabito(
        int id,
        [FromBody] UpdateHabitoRequestDto request)
    {
        var validationResult = await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return await _gestionar.ActualizarAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(RolUsuario.GameMaster))]
    public async Task<IActionResult> EliminarHabito(int id)
    {
        return await _gestionar.EliminarAsync(id) switch
        {
            EstadoBorradoHabito.Eliminado => NoContent(),
            EstadoBorradoHabito.TieneAsociaciones => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "El hábito tiene cumplimientos o recompensas asociados y no se puede eliminar."
            }),
            _ => NotFound()
        };
    }
}
