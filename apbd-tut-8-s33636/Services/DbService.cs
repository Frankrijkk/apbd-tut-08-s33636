using apbd_tut_8_s33636.Data;
using apbd_tut_8_s33636.DTOs;
using apbd_tut_8_s33636.Entities;
using apbd_tut_8_s33636.Exceptions;

namespace apbd_tut_8_s33636.Services;
using Microsoft.EntityFrameworkCore;
public class DbService : IDbService
{
    
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<PCResponseDto>> GetPCs()
    {
        var result = await _context.Pcs.Select(p=>new  PCResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock,
            Warranty = p.Warranty,
            Weight = p.Weight,
        }).ToListAsync();
        
        return result;
    }

    public async Task<PCComponentsDto> GetPC(int id)
    {
        var pc = await _context.Pcs.Where(p => p.Id == id).FirstOrDefaultAsync();
        if (pc == null)
        {
            throw new NotFoundException("PC not found");
        }

        var response = new PCComponentsDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Warranty = pc.Warranty,
            Weight = pc.Weight,
        };
        var query = _context.PCComponents.Where(pcc => pcc.PCId == pc.Id)
            .Join(
                _context.Components,
                pcc => pcc.ComponentCode,
                c => c.Code,
                (pcc, c) => new { pcc, c })
            .Join(
                _context.ComponentManufacturers,
                pair => pair.c.ComponentManufacturerId,
                m => m.Id,
                (pair, m) => new { pair.pcc, pair.c, m })
            .Join(
                _context.ComponentTypes,
                triple => triple.c.ComponentTypeId,
                t => t.Id,
                (triple, t) => new { triple.pcc, triple.c, triple.m, t }
            );
        foreach (var q in query)
        {
            ManufacturerDto manufacturerDto = new ManufacturerDto()
            {
                Id = q.m.Id,
                Abbreviation = q.m.Abbreviation,
                FoundationDate = q.m.FoundationDate,
                FullName = q.m.FullName,
            };

            TypeDto typeDto = new TypeDto()
            {
                Id = q.t.Id,
                Abbreviation = q.t.Abbreviation,
                FullName = q.t.Name
            };

            ComponentDto componentDto = new ComponentDto()
            {
                Code = q.c.Code,
                Description = q.c.Description,
                Name = q.c.Name,
                Manufacturer = manufacturerDto,
                Type = typeDto,
            };


            ComponentAmountDto componentAmountDto = new ComponentAmountDto()
            {
                Amount = q.pcc.Amount,
                Component = componentDto,
            };
            
            response.Components.Add(componentAmountDto);
        }  
    
        
        return response;
    }

    public async Task<PCResponseDto> addPC(CreatePCDto dto)
    {
        PC pc = new PC
        {
            Name = dto.Name,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock,
            Warranty = dto.Warranty,
            Weight = dto.Weight,
        };
        var res =await _context.AddAsync(pc);
        await _context.SaveChangesAsync();
        return new PCResponseDto
        {
            Id = res.Entity.Id,
            Name = res.Entity.Name,
            CreatedAt = res.Entity.CreatedAt,
            Stock = res.Entity.Stock,
            Warranty = res.Entity.Warranty,
            Weight = res.Entity.Weight,
        };
        
    }

    public async Task<PCResponseDto> editPC(int id, EditPCDto dto)
    {
        var pc = await _context.Pcs.Where(p => p.Id == id).FirstOrDefaultAsync();
        if (pc == null)
        {
            throw new NotFoundException("PC not found");
        }

        if (dto.Name != null)
        {
            pc.Name = dto.Name;
        }

        if (dto.Weight != null)
        {
            pc.Weight = dto.Weight.Value;
        }

        if (dto.Warranty != null)
        {
            pc.Warranty = dto.Warranty.Value;
        }

        if (dto.Stock != null)
        {
            pc.Stock = dto.Stock.Value;
        }

        if (dto.CreatedAt != null)
        {
            pc.CreatedAt = dto.CreatedAt.Value;
        }
        await _context.SaveChangesAsync();
        return new PCResponseDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Warranty = pc.Warranty,
            Weight = pc.Weight,
        };
    }

    public async Task deletePC(int id)
    {
        
        var pc = await _context.Pcs.Where(p => p.Id == id).FirstOrDefaultAsync();
        if (pc == null)
        {
            throw new NotFoundException("Pc not found");
        }
        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();
        return;
    }
}