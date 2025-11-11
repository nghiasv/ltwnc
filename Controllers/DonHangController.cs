using QUANLYBANHANG_MVC;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class DonHangController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();
        private bool IsAdmin()
        {
            if (Session["User"] == null || Session["Role"] == null || Session["Role"].ToString().Trim().ToUpper() != "ADMIN")
            {
                return false;
            }
            return true;
        }
        public ActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var tbHOADONs = db.tbHOADON.Include("tbKHANHHANG").OrderByDescending(hd => hd.NGAY);
            return View(tbHOADONs.ToList());
        }
        public ActionResult Details(int? id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            tbHOADON tbHOADON = db.tbHOADON.Find(id);
            if (tbHOADON == null)
            {
                return HttpNotFound();
            }

            var chiTiet = db.tbCHITIETHOADON
                            .Where(ct => ct.MAHOADON == id)
                            .Include("tbSANPHAM")
                            .ToList();

            ViewBag.ChiTietDonHang = chiTiet;

            return View(tbHOADON);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DuyetDon(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            tbHOADON hd = db.tbHOADON.Find(id);
            if (hd != null && hd.TrangThai == "Mới")
            {
                hd.TrangThai = "Đang xử lý";
                db.Entry(hd).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = id });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HuyDon(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            tbHOADON hd = db.tbHOADON.Find(id);
            if (hd != null && (hd.TrangThai == "Mới" || hd.TrangThai == "Đang xử lý"))
            {
                hd.TrangThai = "Đã hủy";
                db.Entry(hd).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = id });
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