using QUANLYBANHANG_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QUANLYBANHANG_MVC.Controllers
{
    public class GioHangController : Controller
    {
        private const string CartSession = "CartSession";

        // === CÁC HÀM XỬ LÝ CHÍNH ===

        // 1. Trang hiển thị giỏ hàng (GET)
        public ActionResult Index()
        {
            List<GioHangItem> lstGioHang = LayGioHang();

            // Tính tổng số lượng và tổng thành tiền
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongThanhTien = TongThanhTien();

            return View(lstGioHang);
        }

        // 2. Action thêm sản phẩm vào giỏ (GET)
        // Dùng [HttpGet] để link đơn giản từ <a>
        [HttpGet]
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            // Lấy giỏ hàng hiện tại từ Session
            List<GioHangItem> lstGioHang = LayGioHang();

            // Kiểm tra xem sản phẩm đã có trong giỏ chưa
            GioHangItem item = lstGioHang.Find(p => p.iMaSP == id);

            if (item == null)
            {
                // Nếu chưa có, tạo mới đối tượng GioHangItem
                item = new GioHangItem(id, quantity);
                lstGioHang.Add(item); // Thêm vào danh sách
            }
            else
            {
                // Nếu đã có, chỉ tăng số lượng
                item.iSoLuong += quantity;
            }

            // Lưu lại Session
            Session[CartSession] = lstGioHang;

            // Chuyển hướng người dùng về trang Giỏ hàng
            return RedirectToAction("Index");
        }


        // === CÁC HÀM PHỤ TRỢ ===

        // 3. Hàm lấy danh sách giỏ hàng từ Session
        private List<GioHangItem> LayGioHang()
        {
            List<GioHangItem> lstGioHang = Session[CartSession] as List<GioHangItem>;

            // Nếu session giỏ hàng chưa tồn tại -> tạo mới
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHangItem>();
                Session[CartSession] = lstGioHang;
            }
            return lstGioHang;
        }

        // 4. Hàm tính tổng số lượng
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHangItem> lstGioHang = Session[CartSession] as List<GioHangItem>;
            if (lstGioHang != null)
            {
                iTongSoLuong = lstGioHang.Sum(n => n.iSoLuong);
            }
            return iTongSoLuong;
        }

        // 5. Hàm tính tổng thành tiền
        private double TongThanhTien()
        {
            double dTongThanhTien = 0;
            List<GioHangItem> lstGioHang = Session[CartSession] as List<GioHangItem>;
            if (lstGioHang != null)
            {
                dTongThanhTien = lstGioHang.Sum(n => n.dThanhTien);
            }
            return dTongThanhTien;
        }
        [ChildActionOnly]
        public ActionResult CartPartial()
        {
            ViewBag.TotalItems = TongSoLuong();
            ViewBag.TotalPrice = TongThanhTien();
            return PartialView("_CartPartial");
        }
        [HttpGet]
        public ActionResult RemoveFromCart(int id)
        {
            List<GioHangItem> lstGioHang = LayGioHang();
            GioHangItem item = lstGioHang.Find(p => p.iMaSP == id);

            if (item != null)
            {
                lstGioHang.Remove(item);
                Session[CartSession] = lstGioHang;
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult UpdateCart(int[] arrMaSP, int[] arrSoLuong)
        {
            List<GioHangItem> lstGioHang = LayGioHang();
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
                    GioHangItem item = lstGioHang.Find(p => p.iMaSP == maSP);
                    if (item != null)
                    {
                        item.iSoLuong = soLuongMoi; 
                    }
                }
                Session[CartSession] = lstGioHang;
            }
            return RedirectToAction("Index");
        }
    }
}
