using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SecureDataAppAuth.Data;
using SecureDataAppAuth.Models;

namespace SecureDataAppAuth.Pages.Contacts
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly SecureDataAppAuth.Data.ApplicationDbContext _context;

        public DeleteModel(SecureDataAppAuth.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Contact Contact { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contacts = await _context.Contact.FirstOrDefaultAsync(m => m.Id == id);

            if (contacts is not null)
            {
                Contact = contacts;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contacts = await _context.Contact.FindAsync(id);
            if (contacts != null)
            {
                Contact = contacts;
                _context.Contact.Remove(Contact);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
