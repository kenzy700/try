using Cantiens.Models;
using Cantiens.repo.irepo;
using Cantiens.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cantiens.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly iFoodItemrepo _repo;
        private readonly iUserrepo _urepo;

        public FoodItemController(iFoodItemrepo repo,iUserrepo urepo) 
        {
        _repo=repo;
            _urepo = urepo;
        }
        // GET: FoodItemrController
        public ActionResult Index()
        {
            var a = _repo.getall();
            var b = _urepo.getalluser();
            return View(a);
        }

        // GET: FoodItemrController/Details/5
        public ActionResult Details(int id)
        {
            var i=_repo.getbyid(id);
            return View(i);
        }

        // GET: FoodItemrController/Create
        public ActionResult Create()
        {
            var n = new FoodItemVM()
            {
                users = _urepo.getalluser().Where(a => a.role == "Admin").ToList()
            };
            return View(n);
        }

        // POST: FoodItemrController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodItemVM vm)
        {
            var i = new FoodItem()
            {
                name = vm.name,
                category = vm.category,
                price = vm.price,
                UserId=vm.UserId,

                
            };
                _repo.add(i);
                return RedirectToAction("Index");
            
        }

        // GET: FoodItemrController/Edit/5
        public ActionResult Edit(int id)
        {
            var vm =_repo.getbyid(id);
            var i = new FoodItemVM()
            {
                name = vm.name,
                category = vm.category,
                price = vm.price,
                UserId = vm.UserId,
                FoodItemId = vm.FoodItemId,
                users = _urepo.getalluser().Where(a => a.role == "Admin").ToList()

            };
            return View(i);
        }

        // POST: FoodItemrController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FoodItemVM vm)
        {
            var i = new FoodItem()
            {
                name = vm.name,
                category = vm.category,
                price = vm.price,
                UserId = vm.UserId,
                FoodItemId = vm.FoodItemId,
            };
            if (ModelState.IsValid)
            {
                _repo.add(i);
                return RedirectToAction("Index");
            }
            return View(i);
         }

        //// GET: FoodItemrController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: FoodItemrController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
           _repo.delte(id);
            return RedirectToAction("Index");
        }
    }
}
