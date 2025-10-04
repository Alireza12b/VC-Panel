using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Contracts.Services
{
    public interface ICheatServices
    {
        Task<TaskResult<CheatDTO>> CreateCheat(CheatDTO cheat, CancellationToken cancellationToken);

        Task<TaskResult<CheatDTO>> GetCheatById(int id, CancellationToken cancellationToken);
        Task<TaskResult<IEnumerable<CheatDTO>>> GetAllCheats(CancellationToken cancellationToken);

        Task<TaskResult<CheatDTO>> DeleteCheat(CheatDTO cheat, CancellationToken cancellationToken);

        Task<TaskResult<CheatDTO>> UpdateCheat(CheatDTO cheat, CancellationToken cancellationToken);
    }
}
