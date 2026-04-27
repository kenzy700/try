using Cantiens.Models;

namespace Cantiens.repo.irepo
{
    public interface iOrderrepo
    {
        void add(Order u);
        void update(Order u);
        void delte(int u);
        Order getbyid(int id);
        List<Order> getall();
    }
}
