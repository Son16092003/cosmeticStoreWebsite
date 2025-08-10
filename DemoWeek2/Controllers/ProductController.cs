using DemoWeek2.AppData;
using DemoWeek2.Models;
using DemoWeek2.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;



namespace DemoWeek2.Controllers
{

    public class ProductController : Controller
    {
        private readonly AppDBContext _context;

        // Constructor: Khởi tạo controller với AppDBContext để truy cập cơ sở dữ liệu
        public ProductController(AppDBContext context)
        {
            _context = context;
        }

        // Action: Hiển thị trang chủ hoặc trang tổng quan sản phẩm (hiện tại là View trống)
        public IActionResult Index()
        {
            return View();
        }

        // Action: Hiển thị trang chi tiết của một sản phẩm
        public IActionResult Detail(int id)
        {
            // Tìm sản phẩm trong cơ sở dữ liệu dựa trên ID
            Product p = (Product)this._context.Products.Find(id);   
            return View(p);// Trả về View với đối tượng sản phẩm
        }

        // Action: Hiển thị danh sách sản phẩm thuộc một danh mục cụ thể
        public IActionResult listpro(int id)
        {
            // Lấy danh sách sản phẩm có CategoryId trùng với ID truyền vào
            List<Product> plist = this._context.Products.Where(c => c.CategoryId == id).ToList();
            return View(plist);
        }




        // Key lưu chuỗi json của Cart
        public const string CARTKEY = "cart";

        //Lấy cart từ Session (danh sách CartItem)
        public List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session;
            string jsoncart = session.GetString(CARTKEY);
            if (jsoncart != null)
            {
                return JsonConvert.DeserializeObject<List<CartItem>>(jsoncart);
            }
            return new List<CartItem>();
        }

        // Xóa cart khỏi session
        public void ClearCart()
        {
            var session = HttpContext.Session;
            session.Remove(CARTKEY);
        }

        // Lưu Cart (Danh sách CartItem) vào session
        public void SaveCartSession(List<CartItem> ls)
        {
            var session = HttpContext.Session;
            string jsoncart = JsonConvert.SerializeObject(ls);
            session.SetString(CARTKEY, jsoncart);
        }

        // Hiện thị giỏ hàng
        [Route("/cart", Name = "cart")]
        public IActionResult Cart()
        {
            return View(GetCartItems());
        }

        /// Thêm sản phẩm vào cart
        [Route("addcart/{productid:int}", Name = "addcart")]
        public IActionResult AddToCart([FromRoute] int productid)
        {

            var product = _context.Products
                .Where(p => p.Id == productid)
                .FirstOrDefault();
            if (product == null)
                return NotFound("Không có sản phẩm");

            // Xử lý đưa vào Cart ...
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.product.Id == productid);
            if (cartitem != null)
            {
                // Đã tồn tại, tăng thêm 1
                cartitem.quantity++;
            }
            else
            {
                //  Thêm mới
                cart.Add(new CartItem() { quantity = 1, product = product });
            }

            // Lưu cart vào Session
            SaveCartSession(cart);
            // Chuyển đến trang hiện thị Cart
            return RedirectToAction(nameof(Cart));
        }

        /// Cập nhật
        [Route("/updatecart", Name = "updatecart")]
        [HttpPost]
        public IActionResult UpdateCart([FromForm] int productid, [FromForm] int quantity)
        {
            // Cập nhật Cart thay đổi số lượng quantity ...
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.product.Id == productid);
            if (cartitem != null)
            {
                // Đã tồn tại, tăng thêm 1
                cartitem.quantity = quantity;
            }
            SaveCartSession(cart);
            // Trả về mã thành công (không có nội dung gì - chỉ để Ajax gọi)
            return Ok();
        }

        /// xóa item trong cart
        [Route("/removecart/{productid:int}", Name = "removecart")]
        public IActionResult RemoveCart([FromRoute] int productid)
        {
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.product.Id == productid);
            if (cartitem != null)
            {
                // Đã tồn tại, tăng thêm 1
                cart.Remove(cartitem);
            }

            SaveCartSession(cart);
            return RedirectToAction(nameof(Cart));
        }


        //CheckOut
        public IActionResult Success()
        {
            return View();
        }

        // Action: Hiển thị form thanh toán
        [HttpGet]
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Giỏ hàng trống!";
                return RedirectToAction("Cart");
            }

            return View(); // Trả về view form ở Bước 1
        }

        // Action: Xử lý quá trình thanh toán và tạo đơn hàng (POST request)
        [HttpPost]
        [Authorize]
        public IActionResult Checkout(double address, double cusId)
        {
            // Lấy giỏ hàng từ Session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Giỏ hàng trống!";
                return RedirectToAction("Cart");
            }

            // Tính tổng tiền
            var total = cart.Sum(c => c.product.Price.GetValueOrDefault() * c.quantity);

            // Tạo đơn hàng mới
            var order = new Order
            {
                UserId = User.Identity.Name ?? "guest", // Dùng Identity nếu có
                CreatedAt = DateTime.Now,
                Status = "Đang xử lý",
                Address = address,
                CusID = cusId,
                Total = total
            };

            _context.Orders.Add(order); // Thêm đơn hàng vào DbSet
            _context.SaveChanges(); // Lưu thay đổi để có được Order.Id

            Console.WriteLine("Order ID sau khi lưu: " + order.Id);


            // Thêm từng sản phẩm vào OrderProduct
            foreach (var item in cart)
            {
                var orderProduct = new OrderProduct
                {
                    OrderId = order.Id.Value,
                    ProductId = item.product.Id,
                    Quantity = item.quantity,
                    Price = item.product.Price
                };
                _context.OrderProducts.Add(orderProduct);
            }

            _context.SaveChanges(); // Lưu tất cả các OrderProduct vào cơ sở dữ liệu

            HttpContext.Session.Remove("cart"); // Xóa giỏ hàng khỏi Session sau khi đặt hàng thành công

            return RedirectToAction("Success"); // Chuyển hướng đến trang thông báo thành công
        }

        

    }

}