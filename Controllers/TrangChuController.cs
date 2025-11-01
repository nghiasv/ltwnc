using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class TrangChuController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();
        public ActionResult Index()
        {
            var sp = db.tbSANPHAM.ToList();
            return View(sp);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var sp = db.tbSANPHAM.Find(id);

            if (sp == null)
                return HttpNotFound();

            return View(sp);
        }
    }
}