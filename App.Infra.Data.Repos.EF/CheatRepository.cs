using App.Domain.Core.Products.Contracts.Repositories;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using App.Infra.Data.SqlSer.EF.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace App.Infra.Data.Repos.EF
{
    public class CheatRepository : ICheatRepository
    {
        private readonly VCDBContext _dbContext;

        public CheatRepository(VCDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskResult<CheatDTO>> CreateCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            var entity = MapToEntity(cheat);
            try
            {
                await _dbContext.Cheats.AddAsync(entity, cancellationToken);
                await SaveChanges(cancellationToken);
            }
            catch (Exception ex)
            {
                return new TaskResult<CheatDTO>
                {
                    IsSuccess = false,
                    Message = ex.Message,
                    Data = MapToDTO(entity)
                };
            }

            return new TaskResult<CheatDTO>
            {
                IsSuccess = true,
                Message = "Cheat created successfully.",
                Data = MapToDTO(entity)
            };
        }

        public async Task<TaskResult<CheatDTO>> DeleteCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Cheats.FindAsync(new object[] { cheat.Id }, cancellationToken);

            if (entity == null)
            {
                return new TaskResult<CheatDTO>
                {
                    IsSuccess = false,
                    Message = "Cheat not found."
                };
            }

            _dbContext.Cheats.Remove(entity);
            await SaveChanges(cancellationToken);

            return new TaskResult<CheatDTO>
            {
                IsSuccess = true,
                Message = "Cheat deleted successfully."
            };
        }

        public async Task<IEnumerable<CheatDTO>> GetAllCheats(CancellationToken cancellationToken)
        {
            return await _dbContext.Cheats
                                   .Include(x => x.CheatOptions)
                                   .AsNoTracking()
                                   .Select(cheat => MapToDTO(cheat))
                                   .ToListAsync(cancellationToken);
        }

        public async Task<CheatDTO?> GetCheatById(int id, CancellationToken cancellationToken)
        {
            var cheat = await _dbContext.Cheats
                                        .Include(x => x.CheatOptions)
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            return cheat == null ? null : MapToDTO(cheat);
        }

        public async Task<TaskResult<CheatDTO>> UpdateCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Cheats.FindAsync(new object[] { cheat.Id }, cancellationToken);

            if (entity == null)
            {
                return new TaskResult<CheatDTO>
                {
                    IsSuccess = false,
                    Message = "Cheat not found."
                };
            }

            entity.Title = cheat.Title;
            entity.EnDescription = cheat.EnDescription;
            entity.FaDescription = cheat.FaDescription;
            entity.IsActive = cheat.IsActive;
            entity.IRRFullPrice = cheat.IRRFullPrice;
            entity.USDFullPrice = cheat.USDFullPrice;
            entity.DetailsFa = cheat.DetailsFa;
            entity.DetailsEn = cheat.DetailsEn;
            entity.CheatOptions = cheat.CheatOptions;

            await SaveChanges(cancellationToken);

            return new TaskResult<CheatDTO>
            {
                IsSuccess = true,
                Message = "Cheat updated successfully.",
                Data = MapToDTO(entity)
            };
        }

        private async Task SaveChanges(CancellationToken cancellationToken)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private static Cheat MapToEntity(CheatDTO dto)
        {
            return new Cheat
            {
                Id = dto.Id,
                Title = dto.Title,
                EnDescription = dto.EnDescription,
                FaDescription = dto.FaDescription,
                IRRFullPrice = dto.IRRFullPrice,
                USDFullPrice = dto.USDFullPrice,
                IsActive = dto.IsActive,
                CheatOptions = dto.CheatOptions,
                ImagePath = dto.ImagePath,
                DetailsEn = dto.DetailsEn,
                DetailsFa = dto.DetailsFa
            };
        }

        private static CheatDTO MapToDTO(Cheat entity)
        {
            return new CheatDTO
            {
                Id = entity.Id,
                Title = entity.Title,
                FaDescription = entity.FaDescription,
                EnDescription = entity.EnDescription,
                USDFullPrice = entity.USDFullPrice,
                IRRFullPrice = entity.IRRFullPrice,
                IsActive = entity.IsActive,
                CheatOptions = entity.CheatOptions,
                ImagePath = entity.ImagePath,
                DetailsEn = entity.DetailsEn,
                DetailsFa = entity.DetailsFa
            };
        }
    }
}
