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

        // How many assets match the same search – used to calculate the number of pages.
        Task<int> GetCountAsync(string? searchTerm, AssetStatus? status);

        // Throws EntityNotFoundException if the asset doesn't exist (or is deleted).
        Task<AssetDetailsDto> GetDetailsAsync(int id);

        // ---------- Management (Step 6, admin only) ----------

        // Like GetAllAsync, but INCLUDING soft-deleted assets.
        Task<IEnumerable<AssetAllDto>> GetAllForManagementAsync(
            string? searchTerm,
            int pageNumber = 1,
            int pageSize = DefaultPageSize);

        Task<int> GetManagementCountAsync(string? searchTerm);

        // Current values for the Edit form. Throws EntityNotFoundException.
        Task<AssetFormDto> GetForEditAsync(int id);

        // Returns the Id of the new asset.
        Task<int> CreateAsync(AssetFormDto model);

        Task EditAsync(int id, AssetFormDto model);

        // Deletes an active asset or restores a deleted one.
        // Returns true if the asset is deleted AFTER the call.
        Task<bool> ToggleDeleteAsync(int id);
    }
}
