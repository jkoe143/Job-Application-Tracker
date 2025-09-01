using JobApplicationTracker.Data;
using JobApplicationTracker.Entities;
using JobApplicationTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace JobApplicationTracker.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Jobs.ToListAsync());
        }

        [HttpGet]
        public IActionResult Add() {             
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([Bind("Id, Title, Company, Status, Location, JobUrl, DateApplied")] JobViewModel job)
        {
            if (ModelState.IsValid)
            {
                Job obj = new Job();
                obj.Title = job.Title;
                obj.Company = job.Company;
                obj.Status = job.Status;
                obj.Location = job.Location;
                obj.JobUrl = job.JobUrl;
                obj.DateApplied = job.DateApplied;
                _context.Add(obj);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            JobViewModel model = new JobViewModel();
            model.Id = job.Id;
            model.Title = job.Title;
            model.Company = job.Company;
            model.Status = job.Status;
            model.Location = job.Location;
            model.JobUrl = job.JobUrl;
            model.DateApplied = job.DateApplied;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id, Title, Company, Status, Location, JobUrl, DateApplied")] JobViewModel job)
        {
            if (id != job.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var obj = new Job()
                {
                    Id = job.Id,
                    Title = job.Title,
                    Company = job.Company,
                    Status = job.Status,
                    Location = job.Location,
                    JobUrl = job.JobUrl,
                    DateApplied = job.DateApplied
                };
                
                _context.Update(obj);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if(job != null)
            {
                _context.Jobs.Remove(job);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
