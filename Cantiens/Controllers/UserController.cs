using Cantiens.Models;
using Cantiens.repo.irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Cantiens.Controllers
{
    public class UserController : Controller
    {
        private readonly iUserrepo _repo;

        public UserController(iUserrepo repo) 
        {
            _repo = repo;
        }
        // GET: UserController
        public ActionResult Index(string?name)
        {
            var m=_repo.getalluser();
            if (!string.IsNullOrEmpty(name))
            {
                m=_repo.getall(name);
            }
            return View(m);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var k=_repo.getbyid(id);

            return View(k);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User u)
        {
           
            
                if (ModelState.IsValid)
                {
                    _repo.add(u);
                    return RedirectToAction("Index");
                }

                return View(u);
            
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var i= _repo.getbyid(id);
            return View(i);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User u)
        {
            if (ModelState.IsValid)
            {
                _repo.update(u);
                return RedirectToAction("Index");
            }
            return View(u);

        }

        //// GET: UserController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: UserController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            _repo.delte(id);
            return RedirectToAction("Index");
        }
    }
}
