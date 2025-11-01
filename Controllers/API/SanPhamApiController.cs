using System.Linq;
using System.Web.Http;

namespace QUANLYBANHANG_MVC.Controllers
{
    [RoutePrefix("api/sanpham")]
    public class SanPhamApiController : ApiController
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();

        // API Lấy tất cả sản phẩm (cho trang Index)
        // GET: /api/sanpham
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetTatCaSanPham()
        {
            var danhSach = db.tbSANPHAM.ToList();
            return Ok(danhSach);
        }

        // API Lấy chi tiết 1 sản phẩm (cho trang Details)
        // GET: /api/sanpham/5
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetSanPham(int id)
        {
            var sanpham = db.tbSANPHAM.Find(id);
            if (sanpham == null)
            {
                return NotFound();
            }
            return Ok(sanpham);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { db.Dispose(); }
            base.Dispose(disposing);
        }
    }
}