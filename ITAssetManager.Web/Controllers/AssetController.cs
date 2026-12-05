using AutoMapper;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.ViewModels.Assets;
using ITAssetManager.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Controllers
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    public class AssetController : BaseController
    {
        private readonly IAssetService assetService;
        private readonly IMapper mapper;
        private readonly ILogger<AssetController> logger;

        public AssetController(
            IAssetService assetService,
            IMapper mapper,
            ILogger<AssetController> logger)
        {
            this.assetService = assetService;
            this.mapper = mapper;
            this.logger = logger;
        }


        [HttpGet]
        public async Task<IActionResult> Index(AssetsIndexViewModel query)
        {
            int totalCount = await this.assetService
                .GetCountAsync(query.SearchTerm, query.Status);


            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)DefaultPageSize));


            if (query.PageNumber > totalPages)
            {
                return RedirectToAction(nameof(Index), new
                {
                    query.SearchTerm,
                    query.Status,
                    PageNumber = totalPages,
                });
            }

            IEnumerable<AssetAllDto> assetDtos = await this.assetService
                .GetAllAsync(query.SearchTerm, query.Status, query.PageNumber);

            query.TotalCount = totalCount;
            query.Assets = this.mapper.Map<IEnumerable<AssetIndexViewModel>>(assetDtos);
            query.Pagination = new PaginationViewModel
            {
                PageNumber = Math.Max(1, query.PageNumber),
                TotalPages = totalPages,
                RouteValues = BuildRouteValues(query),
            };

            return View(query);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                AssetDetailsDto dto = await this.assetService.GetDetailsAsync(id);

                return View(this.mapper.Map<AssetDetailsViewModel>(dto));
            }
            catch (EntityNotFoundException ex)
            {
                this.logger.LogWarning(ex, ex.Message);

                return NotFound();
            }
        }

        private static Dictionary<string, string> BuildRouteValues(AssetsIndexViewModel query)
        {
            var routeValues = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                routeValues[nameof(query.SearchTerm)] = query.SearchTerm;
            }

            if (query.Status.HasValue)
            {
                routeValues[nameof(query.Status)] = query.Status.Value.ToString();
            }

            return routeValues;
        }
    }
}
