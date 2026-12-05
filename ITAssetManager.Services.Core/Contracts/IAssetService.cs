using ITAssetManager.GCommon;
using ITAssetManager.Services.Models.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core.Contracts
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    public interface IAssetService
    {
        Task<IEnumerable<AssetAllDto>> GetAllAsync(
           string? searchTerm,
           AssetStatus? status,
           int pageNumber = 1,
           int pageSize = DefaultPageSize);

        Task<int> GetCountAsync(string? searchTerm, AssetStatus? status);

        Task<AssetDetailsDto> GetDetailsAsync(int id);
    }
}
