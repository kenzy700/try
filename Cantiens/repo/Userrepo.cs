using Cantiens.data;
using Cantiens.Models;
using Cantiens.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cantiens.repo
{
    public class Userrepo:iUserrepo
    {
        private readonly dbcontext _context;

        public Userrepo(dbcontext context) 
        {
            _context = context;
        }
        public List<User> getalluser()
        {
            return _context.users.Include(a=>a.orders).Include(b=>b.staffs).Include(s=>s.foodItems).ToList();
        }
        public void add(User u)
        {
            _context.users.Add(u);
            _context.SaveChanges();
        }

        public void delte(int u)
        {
            var m= _context.users.Find(u);
            _context.users.Remove(m);
            _context.SaveChanges();
        }

        public List<User> getall(string name)
        {
         var rk = _context.users.Where(x=>x.Name.Contains(name)).ToList();
            return rk;
        }

        public User getbyid(int id)
        {
            var m=_context.users.Find(id);
            return m;
        }

        public void update(User u)
        {
            _context.users.Update(u);   
            _context.SaveChanges();
        }
    }
}
