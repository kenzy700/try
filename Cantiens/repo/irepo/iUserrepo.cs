using Cantiens.Models;

namespace Cantiens.repo.irepo
{
    public interface iUserrepo
    {
        void add(User u);
        void update(User u);
        void delte(int u);
        User getbyid(int id);
        List<User> getall(string name);
        List<User> getalluser();

    }
}
