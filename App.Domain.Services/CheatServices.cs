using App.Domain.Core.Products.Contracts.Repositories;
using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace App.Domain.Services
{
    public class CheatServices : ICheatServices
    {
        private readonly ICheatRepository _gameRepository;

        public CheatServices(ICheatRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }
        public async Task<TaskResult<CheatDTO>> CreateCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            var allCheats = await GetAllCheats(cancellationToken);
            if (allCheats.Data.Any(x => x.Title == cheat.Title))
            {
                return new TaskResult<CheatDTO>()
                {
                    IsSuccess = false,
                    Message = "Cheat with this name is already exists!",
                    Data = cheat
                };
            }

            return await _gameRepository.CreateCheat(cheat, cancellationToken);
        }

        public Task<TaskResult<CheatDTO>> DeleteCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<TaskResult<IEnumerable<CheatDTO>>> GetAllCheats(CancellationToken cancellationToken)
        {
            var allCheats = await _gameRepository.GetAllCheats(cancellationToken);
            var result = new TaskResult<IEnumerable<CheatDTO>>()
            {
                IsSuccess = allCheats.Any(),
                Data = allCheats,
                Message = allCheats.Any() ? "" : "There no cheat for sell right now."
            };
            return result;
        }

        public async Task<TaskResult<CheatDTO>> GetCheatById(int id, CancellationToken cancellationToken)
        {
            var data = await _gameRepository.GetCheatById(id, cancellationToken);
            if (data == null)
            {
                return new TaskResult<CheatDTO>()
                {
                    IsSuccess = false,
                    Message = "There is no cheat with this id"
                };
            }

            return new TaskResult<CheatDTO>()
            {
                IsSuccess = true,
                Data = data
            };
        }

        public async Task<TaskResult<CheatDTO>> UpdateCheat(CheatDTO cheat, CancellationToken cancellationToken)
        {
            var currentCheat = await GetCheatById(cheat.Id, cancellationToken);
            if (currentCheat == null)
            {
                return new TaskResult<CheatDTO>()
                {
                    IsSuccess = false,
                    Message = currentCheat!.Message
                };
            }
            return await _gameRepository.UpdateCheat(
                cheat,
                cancellationToken);
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                throw new ArgumentException("Image file is not valid");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/shared/images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
            var extension = Path.GetExtension(imageFile.FileName);
            var uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }
    }
}
