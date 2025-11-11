using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class AdminController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();
        // GET: Admin
        public ActionResult Index()
        {
            if (Session["User"] == null || Session["Role"] == null || Session["Role"].ToString().Trim().ToUpper() != "ADMIN")
            {
                return RedirectToAction("Index","Account");
            }
            int donHangMoi = db.tbHOADON.Count(h => h.TrangThai == "Mới");

            // Đếm tổng số khách hàng
            int tongKhachHang = db.tbKHANHHANG.Count();

            // Đếm tổng số sản phẩm
            int tongSanPham = db.tbSANPHAM.Count();

            // Tính tổng doanh thu (chỉ tính các đơn không bị hủy)
            decimal? tongDoanhThu = db.tbHOADON
                                      .Where(h => h.TrangThai != "Đã hủy")
                                      .Sum(h => (decimal?)h.TONGTIEN) ?? 0;

            // 3. Gửi dữ liệu qua ViewBag
            ViewBag.SoDonHangMoi = donHangMoi;
            ViewBag.TongKhachHang = tongKhachHang;
            ViewBag.TongSanPham = tongSanPham;
            ViewBag.TongDoanhThu = tongDoanhThu;
            return View();
        }
    }
}