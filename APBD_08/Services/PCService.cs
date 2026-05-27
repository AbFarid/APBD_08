using APBD_08.Data;
using APBD_08.DTOs;
using APBD_08.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_08.Services;

// ReSharper disable InconsistentNaming
public class PCService(AppDbContext _context) : IPCService {

    public async Task<IEnumerable<PCResponseDto>> GetAllAsync() {
        return await _context.PCs
            .Select(pc => new PCResponseDto {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PCWithComponentsDto?> GetByIdWithComponentsAsync(int id) {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null) return null;

        return new PCWithComponentsDto {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcc => new PCComponentEntryDto {
                Amount = pcc.Amount,
                Component = new ComponentDto {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    Manufacturer = new ManufacturerDto {
                        Id = pcc.Component.Manufacturer.Id,
                        Abbreviation = pcc.Component.Manufacturer.Abbreviation,
                        FullName = pcc.Component.Manufacturer.FullName,
                        FoundationDate = pcc.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto {
                        Id = pcc.Component.Type.Id,
                        Abbreviation = pcc.Component.Type.Abbreviation,
                        Name = pcc.Component.Type.Name
                    }
                }
            })
        };
    }

    public async Task<PCResponseDto> CreateAsync(PCRequestDto dto) {
        var pc = new PC {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PCResponseDto {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PCResponseDto?> UpdateAsync(int id, PCRequestDto dto) {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null) return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return new PCResponseDto {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> DeleteAsync(int id) {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}