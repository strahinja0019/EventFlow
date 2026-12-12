using Common.Interfaces;
using Common.Models;
using EventPlanner.Services.DocumentGeneration;
using EventPlanner.Services.DocumentStorage.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Controllers
{
    public class EventsController : Controller
    {

        private IEventRepository _eventsRepository;

        public EventsController(IEventRepository eventsRepository)
        {
            _eventsRepository = eventsRepository;
        }

        public IActionResult Index()
        {
            var events = _eventsRepository.GetEvents();

            return View(events);

        }

        public IActionResult Details(int id)
        {
            var singularEvent = _eventsRepository.GetEvent(id);
            if (singularEvent == null)
            {
                TempData["error"] = "No events found";
                return RedirectToAction("Index");
            }

            ViewBag.Sessions = _eventsRepository.GetAllSessionsForEvent(singularEvent);
            return View(singularEvent);
        }

        public IActionResult Search(string search)
        {
            var events = _eventsRepository.GetEvents(search);
            return View("Index", events);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Event e, [FromServices] IWebHostEnvironment host)
        {
            try
            {
                bool exceedsLengths =
                    (e.Title?.Length ?? 0) > 100 ||
                    (e.Category?.Length ?? 0) > 50 ||
                    (e.Description?.Length ?? 0) > 1000 ||
                    (e.Organiser?.Length ?? 0) > 100 ||
                    (e.Venue?.Length ?? 0) > 150 ||
                    (e.ImagePath?.Length ?? 0) > 500;

                if (exceedsLengths)
                {
                    TempData["error"] = "One or more fields exceed the maximum allowed length.";
                    return View();
                }

                var count = _eventsRepository.GetEvent(e.Id);
                if (count == null)
                {
                    _eventsRepository.AddEvent(e);
                    ModelState.Clear();
                    TempData["message"] = "Event added successfully";
                    return View();
                }

                TempData["error"] = "Event already exists";
                return View();
            }
            catch (Exception)
            {
                TempData["error"] = "Event was not added. Check your inputs";
                return View();
            }
        }

        public IActionResult AddSession(Session session)
        {
            var singleEvent = _eventsRepository.GetEvent(session.EventId);
            if (singleEvent == null)
            {
                return RedirectToAction("Index");
            }

            DateTime windowStart = singleEvent.Date;
            DateTime windowEnd = singleEvent.Date.AddHours(24);

            bool outOfBounds = session.StartTime < windowStart || session.EndTime > windowEnd || session.EndTime <= session.StartTime;
            bool overlaps = _eventsRepository.GetAllSessionsForEvent(singleEvent)
                .Any(s => session.StartTime < s.EndTime && session.EndTime > s.StartTime);

            if (outOfBounds || overlaps)
            {
                TempData["error"] = "Session must be within 24 hours of the event start and cannot overlap existing sessions.";
                return RedirectToAction("Details", new { id = session.EventId });
            }
            _eventsRepository.AddSessionToEvent(session);
            return RedirectToAction("Details", new { id = session.EventId });
        }

        public IActionResult GeneratePdf(int eventId, [FromServices] DocumentGenerationService _documentGenerationService, string docType = "poster", string? layout = null)
        {
            var singleEvent = _eventsRepository.GetEvent(eventId) ?? throw new ArgumentException("Event not found"); ;
            ArgumentNullException.ThrowIfNull(singleEvent);

            byte[] pdfBytes = _documentGenerationService.GenerateDocument(singleEvent, docType, layout);

            string cleanLayout = string.IsNullOrWhiteSpace(layout) ? string.Empty : $"_{layout.Trim().ToLowerInvariant()}";
            string fileName = $"{docType}_{singleEvent.Id}{cleanLayout}.pdf";

            string storageResult = _documentGenerationService.SaveDocument(pdfBytes, fileName);

            if (storageResult.StartsWith("/", StringComparison.OrdinalIgnoreCase) ||
                Uri.TryCreate(storageResult, UriKind.Absolute, out _))
            {
                return Redirect(storageResult);
            }
            return File(Convert.FromBase64String(storageResult), "application/pdf", fileName);
        }

    }
}
