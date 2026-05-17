using APBD7.DTOs;
using APBD7.Exceptions;
using APBD7.Infrastructure;
using APBD7.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD7.Service;

public class PCService(AppDbContext ctx) : IPCService
{
    public async Task<IEnumerable<PCResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs.Select(pc => new PCResponse(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
        )).ToListAsync(cancellationToken);
    }

    public async Task<PCWithComponentsResponse> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.PCs
            .Where(pc => pc.Id == id)
            .Select(pc => new PCWithComponentsResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PCComponents.Select(pcc => new PCComponentResponse(
                    pcc.Amount,
                    new ComponentDetailsResponse(
                        pcc.Component.Code,
                        pcc.Component.Name,
                        pcc.Component.Description,
                        new ManufacturerResponse(
                            pcc.Component.ComponentManufacturer.Id,
                            pcc.Component.ComponentManufacturer.Abbreviation,
                            pcc.Component.ComponentManufacturer.FullName,
                            pcc.Component.ComponentManufacturer.FoundationDate.ToString("yyyy-MM-dd")
                        ),
                        new TypeResponse(
                            pcc.Component.ComponentType.Id,
                            pcc.Component.ComponentType.Abbreviation,
                            pcc.Component.ComponentType.Name
                        )
                    )
                ))
            )).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"PC with id {id} not found");
    }

    public async Task<PCResponse> AddAsync(CreatePCRequest request, CancellationToken cancellationToken)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        ctx.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PCResponse(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePCRequest request, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs
            .Where(pc => pc.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(pc => pc.Name, request.Name)
                .SetProperty(pc => pc.Weight, request.Weight)
                .SetProperty(pc => pc.Warranty, request.Warranty)
                .SetProperty(pc => pc.CreatedAt, request.CreatedAt)
                .SetProperty(pc => pc.Stock, request.Stock),
                cancellationToken
            );

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs
            .Where(pc => pc.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }
}