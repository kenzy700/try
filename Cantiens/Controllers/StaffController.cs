using Cantiens.Models;
using Cantiens.repo.irepo;
using Cantiens.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cantiens.Controllers
{
    public class StaffController : Controller
    {
        private readonly iStaffrepo _repo;
        private readonly iUserrepo _userrepo;


        public StaffController(iStaffrepo repo, iUserrepo userrepo)
        {
            _repo=repo;
            _userrepo=userrepo;
        }
        // GET: StaffController
        public ActionResult Index()
        {
            var i=_repo.getall();
            return View(i);
        }

        // GET: StaffController/Details/5
        public ActionResult Details(int id)
        {
            var n=_repo.getbyid(id);
            return View(n);
        }

        // GET: StaffController/Create
        public ActionResult Create()
        {
            var i = new StaffVM()
            {
                users = _userrepo.getalluser().Where(x => x.role == "Admin").ToList()
            };
            return View(i);
        }

        // POST: StaffController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StaffVM vm)
        {
            if (vm.Phone.Length != 11)
            {
                throw new Exception("Enter a 11 number pls");
            }
           
                var i = new Staff()
            {
                JobTitle = vm.JobTitle,
                StaffName = vm.StaffName,
                Phone = vm.Phone,
                Status = vm.Status,
              
                UserId = vm.UserId,
               };
          
                _repo.add(i);
                return RedirectToAction("Index");
            
        }

        // GET: StaffController/Edit/5
        public ActionResult Edit(int id)
        {
            var vm = _repo.getbyid(id);
            var n = new StaffVM()
            {
                JobTitle = vm.JobTitle,
                StaffName = vm.StaffName,
                Phone = vm.Phone,
                Status = vm.Status,
                UserId = vm.UserId,
                StaffId=vm.StaffId,
                users = _userrepo.getalluser().Where(x => x.role == "Admin").ToList()
            };
            return View(n);
        }

        // POST: StaffController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StaffVM vm)
        {
            var n = new Staff()
            {
                JobTitle = vm.JobTitle,
                StaffName = vm.StaffName,
                Phone = vm.Phone,
                Status = vm.Status,
                StaffId = vm.StaffId,
                UserId=vm.UserId,
            };
                _repo.update(n);
                return RedirectToAction("Index");
          
         
        }

        //// GET: StaffController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: StaffController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            _repo.delte(id);
            return RedirectToAction("Index");
        }
    }
}
