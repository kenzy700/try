using Cantiens.Models;

namespace Cantiens.repo.irepo
{
    public interface iFoodItemrepo
    {
        void add(FoodItem u);
        void update(FoodItem u);
        void delte(int u);
        FoodItem getbyid(int id);
        List<FoodItem> getall();
    }
}
