using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QUANLYBANHANG_MVC;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class SANPHAMController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();

        // GET: SANPHAM
        public ActionResult Index()
        {
            if (Session["User"] == null || Session["Role"].ToString().Trim().ToUpper() != "ADMIN")
            {
                return RedirectToAction("Login", "Account");
            }
            var tbSANPHAM = db.tbSANPHAM.Include(t => t.tbDANHMUC);
            return View(tbSANPHAM.ToList());
        }

        // GET: SANPHAM/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAM.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            return View(tbSANPHAM);
        }

        // GET: SANPHAM/Create
        public ActionResult Create()
        {
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUC, "MADANHMUC", "TENDANHMUC");
            return View();
        }

        // POST: SANPHAM/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MASANPHAM,TENSANPHAM,DONGIA,SOLUONG,HINHANH,MOTA,MADANHMUC")] tbSANPHAM tbSANPHAM, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(ImageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/images/"), fileName);
                    ImageFile.SaveAs(path);
                    tbSANPHAM.HINHANH = fileName;
                }
                else
                {
                    tbSANPHAM.HINHANH = "default.png";
                }

                db.tbSANPHAM.Add(tbSANPHAM);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUC, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        // GET: SANPHAM/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAM.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUC, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        // POST: SANPHAM/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MASANPHAM,TENSANPHAM,DONGIA,SOLUONG,HINHANH,MOTA,MADANHMUC")] tbSANPHAM tbSANPHAM, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(ImageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/images/"), fileName);
                    ImageFile.SaveAs(path);
                    tbSANPHAM.HINHANH = fileName; 
                }

                db.Entry(tbSANPHAM).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MADANHMUC = new SelectList(db.tbDANHMUC, "MADANHMUC", "TENDANHMUC", tbSANPHAM.MADANHMUC);
            return View(tbSANPHAM);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbSANPHAM tbSANPHAM = db.tbSANPHAM.Find(id);
            if (tbSANPHAM == null)
            {
                return HttpNotFound();
            }
            return View(tbSANPHAM);
        }

        // POST: SANPHAM/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbSANPHAM tbSANPHAM = db.tbSANPHAM.Find(id);
            db.tbSANPHAM.Remove(tbSANPHAM);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
