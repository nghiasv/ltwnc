using System.Linq;
using System.Web.Http;

namespace QUANLYBANHANG_MVC.Controllers
{
    [RoutePrefix("api/danhmuc")]
    public class DanhMucApiController : ApiController
    {
        private dbQUANLYBANHANGEntities db = new dbQUANLYBANHANGEntities();

        // API Lấy tất cả danh mục (cho sidebar)
        // GET: /api/danhmuc
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetTatCaDanhMuc()
        {
            var danhSach = db.tbDANHMUC.ToList();
            return Ok(danhSach);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { db.Dispose(); }
            base.Dispose(disposing);
        }
    }
}