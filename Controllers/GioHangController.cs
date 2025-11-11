using QUANLYBANHANG_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Data.Entity.Validation;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class GioHangController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();
        public ActionResult Index()
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;

            if (kh == null)
            {
                TempData["Message"] = "Vui lòng đăng nhập để xem giỏ hàng";
                return RedirectToAction("Login", "Account");
            }

            List<GioHangItem> lstGioHang = LayGioHang(kh.MAKHACHHANG);
            ViewBag.TongSoLuong = TongSoLuong(lstGioHang);
            ViewBag.TongThanhTien = TongThanhTien(lstGioHang);

            return View(lstGioHang);
        }
        [HttpGet]
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }
            tbGIOHANG item = db.tbGIOHANG.SingleOrDefault(g => g.MaKhachHang == kh.MAKHACHHANG && g.MaSanPham == id);

            if (item == null)
            {
                item = new tbGIOHANG
                {
                    MaKhachHang = kh.MAKHACHHANG,
                    MaSanPham = id,
                    SoLuong = quantity,
                    NgayTao = DateTime.Now
                };
                db.tbGIOHANG.Add(item);
            }
            else
            {
                item.SoLuong += quantity;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult RemoveFromCart(int id)
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            tbGIOHANG item = db.tbGIOHANG.SingleOrDefault(g => g.MaKhachHang == kh.MAKHACHHANG && g.MaSanPham == id);

            if (item != null)
            {
                db.tbGIOHANG.Remove(item);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult UpdateCart(int[] arrMaSP, int[] arrSoLuong)
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (arrMaSP != null && arrSoLuong != null && arrMaSP.Length == arrSoLuong.Length)
            {
                for (int i = 0; i < arrMaSP.Length; i++)
                {
                    int maSP = arrMaSP[i];
                    int soLuongMoi = arrSoLuong[i];
                    if (soLuongMoi < 1)
                    {
                        soLuongMoi = 1;
                    }

                    tbGIOHANG item = db.tbGIOHANG.SingleOrDefault(g => g.MaKhachHang == kh.MAKHACHHANG && g.MaSanPham == maSP);

                    if (item != null)
                    {
                        item.SoLuong = soLuongMoi;
                    }
                }
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult DatHang()
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<GioHangItem> lstGioHang = LayGioHang(kh.MAKHACHHANG);

            if (!lstGioHang.Any())
            {
                return RedirectToAction("Index");
            }

            try
            {
                tbHOADON hd = new tbHOADON();
                hd.MAKHACHHANG = kh.MAKHACHHANG;
                hd.NGAY = DateTime.Now;
                hd.TONGTIEN = (decimal)TongThanhTien(lstGioHang);
                hd.TrangThai = "Mới";
                db.tbHOADON.Add(hd);
                db.SaveChanges();
                foreach (var item in lstGioHang)
                {
                    tbCHITIETHOADON cthd = new tbCHITIETHOADON();
                    cthd.MAHOADON = hd.MAHOADON;
                    cthd.MASANPHAM = item.iMaSP;
                    cthd.SOLUONG = item.iSoLuong;
                    cthd.DONGIA = (decimal)item.dDonGia;
                    db.tbCHITIETHOADON.Add(cthd);
                }
                db.SaveChanges();
                var cartItems = db.tbGIOHANG.Where(g => g.MaKhachHang == kh.MAKHACHHANG);
                db.tbGIOHANG.RemoveRange(cartItems);
                db.SaveChanges();
                return RedirectToAction("DatHangThanhCong");
            }
            catch (DbEntityValidationException ex)
            {
                string errorMessage = "Lỗi Validation: ";
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errorMessage += $"Thuộc tính: {validationError.PropertyName}, Lỗi: {validationError.ErrorMessage}; ";
                    }
                }
                TempData["Error"] = errorMessage;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Exception rootException = ex;
                while (rootException.InnerException != null)
                {
                    rootException = rootException.InnerException;
                }
                TempData["Error"] = "LỖI GỐC: " + rootException.Message;
                return RedirectToAction("Index");
            }
        }
        public ActionResult DatHangThanhCong()
        {
            return View();
        }
        private List<GioHangItem> LayGioHang(decimal MaKhachHang)
        {
            List<GioHangItem> lstGioHangView = new List<GioHangItem>();
            List<tbGIOHANG> lstGioHangDB = db.tbGIOHANG.Where(g => g.MaKhachHang == MaKhachHang).ToList();
            foreach (var item in lstGioHangDB)
            {
                lstGioHangView.Add(new GioHangItem(item.MaSanPham, item.SoLuong));
            }
            return lstGioHangView;
        }
        private int TongSoLuong(List<GioHangItem> lstGioHang)
        {
            if (lstGioHang == null || !lstGioHang.Any())
            {
                return 0;
            }
            return lstGioHang.Sum(n => n.iSoLuong);
        }
        private double TongThanhTien(List<GioHangItem> lstGioHang)
        {
            if (lstGioHang == null || !lstGioHang.Any())
            {
                return 0;
            }
            return lstGioHang.Sum(n => n.dThanhTien);
        }
        [ChildActionOnly]
        public ActionResult CartPartial()
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh != null)
            {
                List<GioHangItem> lstGioHang = LayGioHang(kh.MAKHACHHANG);
                ViewBag.TotalItems = TongSoLuong(lstGioHang);
                ViewBag.TotalPrice = TongThanhTien(lstGioHang);
            }
            else
            {
                ViewBag.TotalItems = 0;
                ViewBag.TotalPrice = 0;
            }
            return PartialView("_CartPartial");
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