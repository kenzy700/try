using Cantiens.Models;
using Cantiens.repo.irepo;
using Cantiens.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cantiens.Controllers
{
    public class OrderController : Controller
    {
        private readonly iUserrepo _userrepo;
        private readonly iOrderrepo _orderrepo;
        private readonly iStaffrepo _staffrepo;
        private readonly iFoodItemrepo _foodrepo;

        public OrderController(iUserrepo userrepo,iOrderrepo orderrepo,iStaffrepo staffrepo,iFoodItemrepo foodrepo) 
        {
            _userrepo = userrepo;
            _orderrepo=orderrepo;
            _staffrepo=staffrepo;
            _foodrepo=foodrepo;
        }
        // GET: OrderController
        public ActionResult Index()
        {
            var n = _orderrepo.getall();
            return View(n);
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            var n=_orderrepo.getbyid(id);
            return View(n);
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            var n = new OrderVm()
            {
                users=_userrepo.getalluser().Where(a => a.role == "Customer").ToList(),
                staffs=_staffrepo.getall().Where(a=>a.Status=="Available").ToList(),
                fooditems=_foodrepo.getall(),
            };
            return View(n);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderVm vm)
        {
            var a = new Order()
            {
                orderdate = vm.orderdate,
                FoodItemId = vm.FoodItemId,
                UserId = vm.UserId,
                TotalPrice = vm.TotalPrice,
                status = vm.status,
                StaffId = vm.StaffId,
            };
         
                _orderrepo.add(a);
                return RedirectToAction("Index");
           
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            var vm = _orderrepo.getbyid(id);
            var a = new OrderVm()
            {
                orderdate = vm.orderdate,
                FoodItemId = vm.FoodItemId,
                UserId = vm.UserId,
                TotalPrice = vm.TotalPrice,
                status = vm.status,
                StaffId = vm.StaffId,
                OrderId=vm.OrderId,
                users = _userrepo.getalluser().Where(a=>a.role== "Customer").ToList(),
                staffs = _staffrepo.getall().Where(a => a.Status == "Available").ToList(),
                fooditems=_foodrepo.getall()
            };

            return View(a);
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( OrderVm vm)
        {
            var a = new Order()
            {
                orderdate = vm.orderdate,
                FoodItemId = vm.FoodItemId,
                UserId = vm.UserId,
                TotalPrice = vm.TotalPrice,
                status = vm.status,
                StaffId = vm.StaffId,
                OrderId = vm.OrderId,
            };
           
                _orderrepo.update(a);
                return RedirectToAction("Index");
           
        }

        //// GET: OrderController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: OrderController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            _orderrepo.delte(id);
            return RedirectToAction("Index");
        }
    }
}
