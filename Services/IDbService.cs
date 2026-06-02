
using Kolokwium.DTOs;

namespace Kolokwium.Services;

public interface IDbService
{
    Task<MakerDto?> GetMakerAsync(int id);
    Task CreateMakerAsync(CreateMakerDto dto);
    Task<bool> UpdateMakerAsync(int id, UpdateMakerDto dto);
    Task<bool> DeleteMakerAsync(int id);
}
