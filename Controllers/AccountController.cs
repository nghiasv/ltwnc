using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class AccountController : Controller
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var khachHang = db.tbKHANHHANG.FirstOrDefault(kh => kh.TAIKHOAN == username && kh.MATKHAU == password);

                    if (khachHang != null)
                    {
                        Session["User"] = khachHang;
                        Session["Username"] = khachHang.HOTEN;
                        Session["Role"] = "CUSTOMER"; 
                        Session["UserID"] = khachHang.MAKHACHHANG;
                        return RedirectToAction("Index", "TrangChu");
                    }

                    var user = db.psGetTableLOGIN(username, password).FirstOrDefault();
                    if (user != null)
                    {
                        Session["User"] = user;
                        Session["Username"] = user.USERNAME;
                        Session["Role"] = user.TYPE_OF_PARTY.Trim();
                        Session["UserID"] = user.PARTY_ID;

                        if (user.TYPE_OF_PARTY.Trim().ToUpper() == "ADMIN")
                        {
                            return RedirectToAction("Index", "Admin");
                        }
                        else
                        {
                            return RedirectToAction("Index", "TrangChu");
                        }
                    }

                    ViewBag.Error = "Đăng nhập thất bại! Sai tên đăng nhập hoặc mật khẩu.";
                    return View();
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Đã xảy ra lỗi: " + ex.Message;
                    return View();
                }
            }
            return View();
        }
        public ActionResult LichSuDonHang()
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                TempData["Message"] = "Vui lòng đăng nhập để xem lịch sử đơn hàng.";
                return RedirectToAction("Login", "Account");
            }
            var danhSachDonHang = db.tbHOADON
                                    .Where(h => h.MAKHACHHANG == kh.MAKHACHHANG)
                                    .OrderByDescending(h => h.NGAY)
                                    .ToList();

            return View(danhSachDonHang);
        }
        // GET: /Account/ChiTietDonHang/5
        public ActionResult ChiTietDonHang(int? id)
        {
            tbKHANHHANG kh = Session["User"] as tbKHANHHANG;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbHOADON hoaDon = db.tbHOADON.Find(id);
            if (hoaDon == null)
            {
                return HttpNotFound();
            }
            if (hoaDon.MAKHACHHANG != kh.MAKHACHHANG)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }
            var chiTiet = db.tbCHITIETHOADON
                            .Where(ct => ct.MAHOADON == id)
                            .Include("tbSANPHAM") 
                            .ToList();

            ViewBag.ChiTietDonHang = chiTiet;

            return View(hoaDon);
        }
        [HttpGet]
        public ActionResult DangKy()
        {
            if (TempData["Error"] != null)
            {
                ViewBag.ErrorMessage = TempData["Error"];
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(tbKHANHHANG model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    string errors = "Dữ liệu nhập không hợp lệ: ";
                    foreach (var state in ModelState.Values)
                    {
                        foreach (var error in state.Errors)
                        {
                            errors += error.ErrorMessage + "; ";
                        }
                    }
                    TempData["Error"] = errors;
                    return RedirectToAction("DangKy");
                }

                var checkKhachHang = db.tbKHANHHANG.FirstOrDefault(kh => kh.TAIKHOAN == model.TAIKHOAN);
                if (checkKhachHang != null)
                {
                    TempData["Error"] = "Tài khoản này đã tồn tại.";
                    return RedirectToAction("DangKy");
                }
                var checkParty = db.PARTY.FirstOrDefault(p => p.USERNAME == model.TAIKHOAN);
                if (checkParty != null)
                {
                    TempData["Error"] = "Tài khoản này đã tồn tại.";
                    return RedirectToAction("DangKy");
                }
                PARTY newParty = new PARTY();
                newParty.USERNAME = model.TAIKHOAN;
                newParty.PASSWORD = model.MATKHAU;
                newParty.TYPE_OF_PARTY = "CUSTOMER";
                db.PARTY.Add(newParty);
                db.SaveChanges();
                model.MAKHACHHANG = newParty.PARTY_ID;
                db.tbKHANHHANG.Add(model);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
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
                return RedirectToAction("DangKy");
            }
            catch (Exception ex)
            {
                // Bắt các lỗi CSDL khác
                Exception rootException = ex;
                while (rootException.InnerException != null)
                {
                    rootException = rootException.InnerException;
                }
                TempData["Error"] = "LỖI GỐC: " + rootException.Message;
                return RedirectToAction("DangKy");
            }
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index","TrangChu");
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