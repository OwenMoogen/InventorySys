using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office},{RoleConstant.Outlet}")]
    public class HomeController : Controller
    {
        private readonly ILogger _logger;
        private readonly IHomeService _homeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ILogger<HomeController> logger, ILoggerFactory loggerFactory, IHomeService homeService, UserManager<ApplicationUser> userManager)
        {
            _logger = loggerFactory.CreateLogger("HomeController");
            _homeService = homeService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(Dashboard vm)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            _logger.LogInformation("Hello, this is the index!");

            if (!userRoles.Contains(RoleConstant.Outlet))
            {
                vm = await _homeService.GetSummaryOfDashboard(vm);

                var bookingList = await _homeService.FilterDailySalesByTransactionTypeByDateRange(vm, "Booking");
                vm.bookingList = bookingList.data;

                var cashBillList = await _homeService.FilterDailySalesByTransactionTypeByDateRange(vm, "Cash");
                vm.cashBillList = cashBillList.data;

            }

            return View(vm);
        }

    }
}