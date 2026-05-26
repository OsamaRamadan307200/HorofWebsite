using System.ComponentModel.Design;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class UnitService : IUnitService
    {
        private readonly HorofContentContext _context;
        public UnitService(HorofContentContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Unit>> GetAllUnits(string levelUrl, bool trackChanges)
        {
            var level = await _context.Levels.AsNoTracking().FirstOrDefaultAsync(x => x.Url == levelUrl);
            if (level is null)
            {
                throw new NotImplementedException();
            }

            var Units = await _context.Units.Where(x => x.LevelId == level.Id).Include(y=>y.Lessons).ToListAsync();
            return Units;

        }

        public async Task<Unit> GetUnit(string unitUrl, bool trackChanges)
        {
            var Unit = await _context.Units.AsNoTracking().FirstOrDefaultAsync(x => x.Url == unitUrl);
            return Unit;
        }
    }
}
