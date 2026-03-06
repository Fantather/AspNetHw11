using AspNetHw11.Data;
using AspNetHw11.Mappers;
using AspNetHw11.Models.Domain;
using AspNetHw11.Models.Domain.UserTask.ViewModels;
using AspNetHw11.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetHw11.Controllers
{
    [Authorize]
    public class UserTasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserTasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("Tasks", Name = "TasksIndex")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.UserTasks
                        .AsNoTracking()
                        .Select(t => new UserTaskViewModel(t.Title, t.Description, t.IsDone))
                        .ToListAsync());
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserTaskInputModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            _context.Add(inputModel.ToDomain());
            await _context.SaveChangesAsync();

            return RedirectToRoute("TasksIndex");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            UserTask? targetTask = await _context.UserTasks.FindAsync(id);

            if (targetTask is null)
            {
                return NotFound();
            }

            return View(targetTask.ToInputModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserTaskEditInputModel editedTask)
        {
            if (!ModelState.IsValid)
            {
                return View(editedTask);
            }

            int updatedRows = await _context.UserTasks
                .Where(t => t.Id == editedTask.Id)
                .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.Title, editedTask.Title)
                .SetProperty(t => t.Description, editedTask.Description)
                .SetProperty(t => t.IsDone, editedTask.IsDone)
                );

            if(updatedRows == 0)
            {
                return NotFound();
            }

            return RedirectToRoute("TasksIndex");
        }


        [HttpPost]
        public async Task<IActionResult>  Delete(int id)
        {
            int deletedRows = await _context.UserTasks
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync();

            if (deletedRows == 0)
            {
                return NotFound();
            }

            return RedirectToRoute("TasksIndex");
        }
    }
}
