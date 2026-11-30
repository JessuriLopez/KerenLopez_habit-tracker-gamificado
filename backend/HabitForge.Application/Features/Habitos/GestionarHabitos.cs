using HabitForge.Application.Features.Habitos.DTOs;
using HabitForge.Application.Interfaces;
using HabitForge.Domain.Entities;

namespace HabitForge.Application.Features.Habitos;

public enum EstadoBorradoHabito { Eliminado, Inexistente, TieneAsociaciones }

public sealed class GestionarHabitos(IHabitoRepository habitos)
{
    public async Task<HabitoResponseDto[]> ListarAsync()
    {
        var catalogo = await habitos.GetAllAsync();
        return catalogo.Select(Mapear).ToArray();
    }

    public async Task<HabitoResponseDto?> ConsultarAsync(int id)
    {
        var habito = await habitos.GetByIdAsync(id);
        return habito is null ? null : Mapear(habito);
    }

    public async Task<HabitoResponseDto> CrearAsync(CreateHabitoRequestDto solicitud)
    {
        var habito = await habitos.AddAsync(new HabitoGlobal { Nombre = solicitud.Nombre });
        return Mapear(habito);
    }

    public async Task<bool> ActualizarAsync(int id, UpdateHabitoRequestDto solicitud)
    {
        var habito = await habitos.GetByIdAsync(id);
        if (habito is null) return false;

        habito.Nombre = solicitud.Nombre;
        await habitos.UpdateAsync(habito);
        return true;
    }

    public async Task<EstadoBorradoHabito> EliminarAsync(int id)
    {
        var habito = await habitos.GetByIdAsync(id);
        if (habito is null) return EstadoBorradoHabito.Inexistente;

        return await habitos.IntentarEliminarAsync(habito)
            ? EstadoBorradoHabito.Eliminado
            : EstadoBorradoHabito.TieneAsociaciones;
    }

    private static HabitoResponseDto Mapear(HabitoGlobal habito) =>
        new() { Id = habito.Id, Nombre = habito.Nombre };
}
