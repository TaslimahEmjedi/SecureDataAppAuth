using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SecureDataAppAuth.Data;
using SecureDataAppAuth.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;


namespace SecureDataAppAuth.Pages.Contacts
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly SecureDataAppAuth.Data.ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public IList<Contact> Contact { get; set; } = default!;
        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            Contact = await _context.Contact
                .Where(c => c.OwnerID == userId)
                .ToListAsync();
        }
    }
}
