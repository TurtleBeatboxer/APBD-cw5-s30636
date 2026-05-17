using CodeFirst.Data;
using CodeFirst.DTOs;
using CodeFirst.Entities;
using CodeFirst.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
   public async Task<PcsComponentsDto> GetPCsComponentsById(int id)
    {
        var res = await _dbContext.Pcs
            .Where(c => c.Id == id)
            .Select(pc => new PcsComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PcComponents.Select(pcc => new PcComponentDetailDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDetailDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.ComponentManufacturer.Id,
                            Abbreviation = pcc.Component.ComponentManufacturer.Abbeviation, 
                            FullName = pcc.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate 
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcc.Component.ComponentType.Id,
                            Abbreviation = pcc.Component.ComponentType.Abbreviation,
                            Name = pcc.Component.ComponentType.Name
                        }
                    }
                })
            }).FirstOrDefaultAsync();
        
        if (res == null)
        {
            throw new NotFoundException();
        }
        
        return res;
    }
    
    public async Task<IEnumerable<PcDto>> GetAllPcs()
    {
        var res = await _dbContext.Pcs.Select(pc => new PcDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            Warranty = pc.Warranty,
            Weight = pc.Weight,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
        }).ToListAsync();
        
        if (res == null)
        {
            throw new NotFoundException();
        }
        
        return res;
    }

    public async Task<PcDto> AddPcAsync(AddPcDto addPcDto)
    {
        var pc = new PC()
        {
            Name = addPcDto.Name,
            Weight = addPcDto.Weight,
            Warranty = addPcDto.Warranty,
            Stock = addPcDto.Stock,
            CreatedAt = addPcDto.CreatedAt
        };
        await _dbContext.AddAsync(pc);
        await _dbContext.SaveChangesAsync();
        
        return new PcDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePcAsync(int id, UpdatePcDto updatePcDto)
    {
        var PC = await _dbContext.Pcs.FirstOrDefaultAsync(pc => pc.Id == id);
        if (PC == null)
        {
            throw new NotFoundException();
        }

        PC.Name = updatePcDto.Name;
        PC.Weight = updatePcDto.Weight;
        PC.Warranty = updatePcDto.Warranty;
        PC.Stock = updatePcDto.Stock;
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePcByIdAsync(int id)
    {
        var affectedRows2 = await _dbContext.Pcs.Where(pc => pc.Id == id).ExecuteDeleteAsync();
        if (affectedRows2 == 0)
        {
            throw new NotFoundException();
        }
    }
}