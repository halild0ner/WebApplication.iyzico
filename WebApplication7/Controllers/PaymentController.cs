using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class PaymentController : Controller
    {
        private readonly Options _options;
        public PaymentController(IConfiguration configuration)
        {
            _options = new Options
            {
                ApiKey = configuration["Iyzipay:ApiKey"],
                SecretKey = configuration["Iyzipay:SecretKey"],
                BaseUrl = configuration["Iyzipay:BaseUrl"]
            };
        }
        public async Task<IActionResult> Index()
        {
            var request = new CreateCheckoutFormInitializeRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString(),
                Price = "99.00",
                PaidPrice = "99.00",
                Currency = "TRY",
                BasketId = "B123",
                PaymentGroup = "PaymentGroup.PRODUCT",
                CallbackUrl = "https://localhost:7052/Payment/Callback"
            };

            request.Buyer = new Buyer
            {
                Id = "BY1",
                Name = "Ali",
                Surname = "Veli",
                GsmNumber = "+905350000000",
                Email = "ali@veli.com",
                IdentityNumber = "74300864791",
                RegistrationAddress = "Istanbul",
                Ip = "85.34.78.112",
                City = "Istanbul",
                Country = "Turkey"
            };

            Address address = new Address
            {
                ContactName = "Ali Veli",
                City = "Istanbul",
                Country = "Turkey",
                Description = "açıklama",
                ZipCode = "27000"
            };

            request.ShippingAddress = address;
            request.BillingAddress = address;

            request.BasketItems = new List<BasketItem>
        {
            new BasketItem
            {
                Id = "BI101",
                Name = "T-Shirt",
                Category1 = "Giyim",
                ItemType = BasketItemType.PHYSICAL.ToString(),
                Price = "99.00"
            }
        };

            CheckoutFormInitialize checkoutForm = await
                CheckoutFormInitialize.Create(request, _options);

            //ViewBag.CheckoutFormContent = checkoutForm.CheckoutFormContent;
            //return View();

            if (string.IsNullOrEmpty(checkoutForm.CheckoutFormContent))
            {
                return Content(
                    "FORM GELMEDİ ❌ <br/>" +
                    checkoutForm.ErrorMessage
                );
            }

            ViewBag.CheckoutFormContent = checkoutForm.CheckoutFormContent;
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Callback(string token)
        {
            var request = new RetrieveCheckoutFormRequest
            {
                Token = token
            };

            CheckoutForm checkoutForm = await
                CheckoutForm.Retrieve(request, _options);
            if(checkoutForm.PaymentStatus == "SUCCESS")
            {
                PaymentResultViewModel model = new PaymentResultViewModel
                {
                    ErrorMessage = string.Empty,
                    OrderId = $"STS0000{checkoutForm.PaymentId}",
                    PaidPrice = checkoutForm.PaidPrice,
                    PaymentId = checkoutForm.PaymentId,
                    PaymentStatus = checkoutForm.PaymentStatus
                };
                return View("Result",model);
            }
            else
            {
                PaymentResultViewModel model = new PaymentResultViewModel
                {
                    ErrorMessage = checkoutForm.ErrorMessage,
                    OrderId = string.Empty,
                    PaidPrice = "0.00",
                    PaymentId = string.Empty,
                    PaymentStatus = checkoutForm.PaymentStatus
                };
                return View("Result", model);
            }

                //return View("Result", checkoutForm);
        }
        public IActionResult Result()
        {
            return View();
        }
    }
}
