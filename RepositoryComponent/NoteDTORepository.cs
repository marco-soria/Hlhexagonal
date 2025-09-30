using ApplicationComponent.DTOs;
using DomainComponent.Interfaces;
using Microsoft.EntityFrameworkCore;
using RepositoryComponent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryComponent
{
    public class NoteDTORepository : ICommonRepository<NoteDTO>
    {
        private readonly ItemsDbContext _context;
        public NoteDTORepository(ItemsDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(NoteDTO item)
        {
            var model = new NoteModel()
            {
                Message = item.Message,
                ItemId = item.ItemId,
                Color = item.Color,
                CreatedDate = DateTime.Now
            };

            _context.NotesModel.Add(model);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<NoteDTO>> GetAllAsync()
        {
            return await _context.NotesModel
                .Select(n => new NoteDTO
                {
                    Id = n.Id,
                    Message = n.Message,
                    ItemId = n.ItemId,
                    Color = n.Color,
                }).ToListAsync();
        }
    }
}
