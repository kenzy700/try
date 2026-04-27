using Cantiens.data;
using Cantiens.Models;
using Cantiens.repo.irepo;
using Microsoft.EntityFrameworkCore;

namespace Cantiens.repo
{
    public class Orderrepo:iOrderrepo
    {
        private readonly dbcontext _context;

        public Orderrepo(dbcontext context)
        {
            _context = context;
        }

        public void add(Order u)
        {
            _context.orders.Add(u);
            _context.SaveChanges();
        }

        public void delte(int u)
        {
            var m = _context.orders.Find(u);
            _context.orders.Remove(m);
            _context.SaveChanges();
        }

        public List<Order> getall()
        {
            var rk = _context.orders.Include(v=>v.user).Include(m=>m.FoodItem).Include(s=>s.staff).ToList();
            return rk;
        }

        public Order getbyid(int id)
        {
            var m = _context.orders.Find(id);
            return m;
        }

        public void update(Order u)
        {
            _context.orders.Update(u);
            _context.SaveChanges();
        }
    }
}
