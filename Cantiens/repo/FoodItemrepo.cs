using Cantiens.data;
using Cantiens.Models;
using Cantiens.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cantiens.repo
{
    public class FoodItemrepo:iFoodItemrepo
    {
        private readonly dbcontext _context;

        public FoodItemrepo(dbcontext context)
        {
            _context = context;
        }

        public void add(FoodItem u)
        {
            _context.fooditems.Add(u);
            _context.SaveChanges();
        }

        public void delte(int u)
        {
            var m = _context.fooditems.Find(u);
            _context.fooditems.Remove(m);
            _context.SaveChanges();
        }

        public List<FoodItem> getall()
        {
            var rk = _context.fooditems.Include(x=>x.user).Include(a=>a.orders).ToList();
            return rk;
        }

        public FoodItem getbyid(int id)
        {
            var m = _context.fooditems.Find(id);
            return m;
        }

        public void update(FoodItem u)
        {
            _context.fooditems.Update(u);
            _context.SaveChanges();
        }
    }
}
