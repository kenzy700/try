using Cantiens.data;
using Cantiens.Models;
using Cantiens.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cantiens.repo
{
    public class Staffrepo:iStaffrepo
    {
        private readonly dbcontext _context;

        public Staffrepo(dbcontext context)
        {
            _context = context;
        }

        public void add(Staff u)
        {
            _context.staffs.Add(u);
            _context.SaveChanges();
        }

        public void delte(int u)
        {
            var m = _context.staffs.Find(u);
            _context.staffs.Remove(m);
            _context.SaveChanges();
        }

        public List<Staff> getall()
        {
           
            return _context.staffs
                .Include(x => x.user)
                .ToList();
        }
        

        public Staff getbyid(int id)
        {
            var m = _context.staffs.Find(id);
            return m;
        }

        public void update(Staff u)
        {
            _context.staffs.Update(u);
            _context.SaveChanges();
        }
    }
}
