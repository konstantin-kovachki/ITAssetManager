using AutoMapper;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assignments;
using ITAssetManager.ViewModels.Assignments;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Controllers
{
    public class MyAssetsController : BaseController
    {
        private readonly IAssignmentService assignmentService;
        private readonly IMapper mapper;

        public MyAssetsController(IAssignmentService assignmentService, IMapper mapper)
        {
            this.assignmentService = assignmentService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string userId = this.GetUserId()!;

            var model = new MyAssetsViewModel
            {
                EmployeeName = await this.assignmentService.GetEmployeeNameByUserIdAsync(userId),
            };

            if (model.IsLinkedToEmployee)
            {
                IEnumerable<AssignmentAllDto> dtos = await this.assignmentService.GetByUserIdAsync(userId);
                var assignments = this.mapper.Map<List<AssignmentIndexViewModel>>(dtos);

                model.CurrentAssets = assignments.Where(a => a.IsActive).ToList();
                model.History = assignments.Where(a => !a.IsActive).ToList();
            }

            return View(model);
        }
    }
}
