using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Contracts.Repositories
{
    public interface ICheatRepository
    {
        Task<TaskResult<CheatDTO>> CreateCheat(CheatDTO cheat, CancellationToken cancellationToken);

        Task<CheatDTO?> GetCheatById(int id, CancellationToken cancellationToken);
        Task<IEnumerable<CheatDTO>> GetAllCheats(CancellationToken cancellationToken);

        Task<TaskResult<CheatDTO>> DeleteCheat(CheatDTO cheat, CancellationToken cancellationToken);

        Task<TaskResult<CheatDTO>> UpdateCheat(CheatDTO cheat, CancellationToken cancellationToken);
    }
}
