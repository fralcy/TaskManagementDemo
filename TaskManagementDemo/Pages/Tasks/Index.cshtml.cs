using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskManagementDemo.Data;
using TaskManagementDemo.Models;

namespace TaskManagementDemo.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<TodoTask> Tasks { get; set; } = default!;
        public string CurrentFilter { get; set; } = "All";

        public async Task OnGetAsync(string? filter)
        {
            CurrentFilter = filter ?? "All";

            IQueryable<TodoTask> tasksQuery = _context.TodoTasks;

            tasksQuery = CurrentFilter switch
            {
                "Completed" => tasksQuery.Where(t => t.IsCompleted),
                "Pending" => tasksQuery.Where(t => !t.IsCompleted),
                "High" => tasksQuery.Where(t => t.Priority == "High"),
                _ => tasksQuery
            };

            Tasks = await tasksQuery
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
    }
}