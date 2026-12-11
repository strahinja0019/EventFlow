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
        private DocumentGenerationService _documentGenerationService;
        private IDocumentStorage _documentStorage;

        public EventsController(IEventRepository eventsRepository, DocumentGenerationService documentGenerationService, IDocumentStorage documentStorage)
        {
            _eventsRepository = eventsRepository;
            _documentGenerationService = documentGenerationService;
            _documentStorage = documentStorage;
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
                var count = _eventsRepository.GetEvent(e.Id);
                if (count == null)
                {

                    _eventsRepository.AddEvent(e);
                    ModelState.Clear(); // Clear the form after successful submission, found this on DEV Community.
                    TempData["message"] = "Event added successfully";
                }
                else
                {
                    TempData["error"] = "Event already exists";
                }

            }
            catch (Exception ex)
            {
                TempData["error"] = "Event was not added. Check your inputs";
            }
            return View();

        }

        public IActionResult GeneratePdf(Event singleEvent, string docType = "poster", string? layout = null)
        {
            ArgumentNullException.ThrowIfNull(singleEvent);

            byte[] pdfBytes = _documentGenerationService.GenerateDocument(singleEvent, docType, layout);

            string cleanDocType = string.IsNullOrWhiteSpace(docType) ? "document" : docType.Trim().ToLowerInvariant();
            string cleanLayout = string.IsNullOrWhiteSpace(layout) ? string.Empty : $"_{layout.Trim().ToLowerInvariant()}";
            string fileName = $"{cleanDocType}_{singleEvent.Id}{cleanLayout}.pdf";

            string storageResult = _documentStorage.UploadDocument(pdfBytes, fileName);

            // HostedDocumentStorage returns a relative path like "/documents/poster_minimal.pdf" (or full URL)
            if (storageResult.StartsWith("/", StringComparison.OrdinalIgnoreCase) ||
                Uri.TryCreate(storageResult, UriKind.Absolute, out _))
            {
                return Redirect(storageResult);
            }
            return File(Convert.FromBase64String(storageResult), "application/pdf", fileName); //I didnt want to use the pdfBytes directly because it is defeating the purpose of the storage service.
        }

    }
}
