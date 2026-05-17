using CodeFirst.DTOs;
using CodeFirst.Entities;

namespace CodeFirst.Services;

public interface IDbService
{
    Task<PcsComponentsDto> GetPCsComponentsById(int id);
    Task<PcDto> AddPcAsync(AddPcDto addPcDto);
    Task UpdatePcAsync(int id, UpdatePcDto updatePcDto);
    Task RemovePcByIdAsync(int id);
    Task<IEnumerable<PcDto>> GetAllPcs();
}