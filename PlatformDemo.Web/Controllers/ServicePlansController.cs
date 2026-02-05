using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data;
using PlatformDemo.Web.Models;

namespace PlatformDemo.Web.Controllers
{
    public class ServicePlansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicePlansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ServicePlansController
        public async Task<IActionResult> Index()
        {
            // Query ServicePlans including Timesheets
            var servicePlans = await _context.ServicePlans
                .Include(sp => sp.Timesheets)
                .Select(sp => new ServicePlanListViewModel
                {
                    ServicePlanId = sp.Id,
                    DateOfPurchase = sp.DateOfPurchase,
                    TimesheetCount = sp.Timesheets.Count
                })
                .ToListAsync();

            return View(servicePlans);
        }

        // GET: ServicePlansController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ServicePlansController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ServicePlansController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ServicePlansController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ServicePlansController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ServicePlansController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ServicePlansController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
