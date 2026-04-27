using Cantiens.Models;

namespace Cantiens.repo.irepo
{
    public interface iStaffrepo
    {
        void add(Staff u);
        void update(Staff u);
        void delte(int u);
        Staff getbyid(int id);
        List<Staff> getall();
    }
}
