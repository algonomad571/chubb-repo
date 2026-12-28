using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.Controllers
{
    public class ReservationController : Controller
    {
        // Action 1: Book - stores values in TempData, ViewData, and ViewBag, then redirects
        public IActionResult Book()
        {
            // 1. Booking confirmation message in TempData (survives a redirect)
            TempData["ConfirmationMessage"] = "Your hotel reservation is confirmed!";
            TempData["PeekMessage"] = "Your hotel reservation is confirmed! (Retained using TempData.Peek())";
            TempData["KeepMessage"] = "Your hotel reservation is confirmed! (Retained using TempData.Keep())";

            // 2. Hotel name in ViewData (lost after redirect)
            ViewData["HotelName"] = "Grand Horizon Hotel";

            // 3. Room type in ViewBag (lost after redirect)
            ViewBag.RoomType = "Deluxe Suite";

            // 4. Redirect to Confirmation action (causes a new HTTP GET request)
            return RedirectToAction("Confirmation");
        }

        // Action 2: Confirmation - displays retained values and demonstrates Keep() & Peek()
        public IActionResult Confirmation()
        {
            // Normal read: present after redirect, cleared after page refresh
            ViewBag.NormalTempData = TempData["ConfirmationMessage"];

            // TempData.Peek(): reads value WITHOUT marking it for deletion
            ViewBag.PeekedTempData = TempData.Peek("PeekMessage");

            // TempData.Keep(): reads value normally, then explicitly keeps it for the next request
            ViewBag.KeptTempData = TempData["KeepMessage"];
            if (ViewBag.KeptTempData != null)
            {
                TempData.Keep("KeepMessage");
            }

            return View();
        }
    }
}
