using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarCareApp.Pages
{
    public class NotificationsModel : PageModel
    {
        private readonly AppDbContext _db;

        public NotificationsModel(AppDbContext db)
        {
            _db = db;
        }

        public List<Notification> AllNotifications { get; set; } = new();

        public async Task OnGetAsync()
        {
            AllNotifications = await _db.Notifications
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        // ---- Mark single as read ----
        public async Task<IActionResult> OnPostMarkReadAsync(int id)
        {
            var notif = await _db.Notifications.FindAsync(id);
            if (notif != null)
            {
                notif.IsRead = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // ---- Mark single as unread ----
        public async Task<IActionResult> OnPostMarkUnreadAsync(int id)
        {
            var notif = await _db.Notifications.FindAsync(id);
            if (notif != null)
            {
                notif.IsRead = false;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // ---- Mark all as read ----
        public async Task<IActionResult> OnPostMarkAllReadAsync()
        {
            var unread = await _db.Notifications.Where(n => !n.IsRead).ToListAsync();
            foreach (var n in unread)
                n.IsRead = true;
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}