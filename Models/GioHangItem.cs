using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QUANLYBANHANG_MVC.Models
{
    public class GioHangItem
    {
        // Phải có dòng này để kết nối CSDL
        dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();

        // Tên thuộc tính phải khớp với file View (Index.cshtml)
        public int iMaSP { get; set; }
        public string sTenSP { get; set; }
        public string sHinhAnh { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }
        public double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // PHẢI có hàm khởi tạo này để Controller (GioHangController) gọi
        public GioHangItem(int MaSP, int SoLuong = 1)
        {
            // Lấy sản phẩm từ database
            tbSANPHAM sp = db.tbSANPHAM.Single(n => n.MASANPHAM == MaSP);

            if (sp != null)
            {
                this.iMaSP = MaSP;
                this.sTenSP = sp.TENSANPHAM;
                this.sHinhAnh = sp.HINHANH;
                // Chuyển đổi từ kiểu decimal? (nullable) sang double, nếu null thì gán = 0
                this.dDonGia = (double)sp.DONGIA.GetValueOrDefault(0);
                this.iSoLuong = SoLuong;
            }
        }
    }
    
}