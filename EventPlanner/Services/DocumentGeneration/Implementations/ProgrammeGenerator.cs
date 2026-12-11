using Common.Interfaces;
using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventPlanner.Services.DocumentGeneration.Implementations
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        private readonly IEventRepository _eventRepository;

        public ProgrammeGenerator(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }
        //ALL SESSIONS IN THE EVENT, DOES NOT USE LAYOUT STRATEGY, IT IS A PROGRAMME, NOT A POSTER
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            List<Session> sessions = _eventRepository.GetAllSessionsForEvent(eventItem).ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Grey.Darken4));

                    // Left-aligned title, clean/minimal formatting (event title & date)
                    page.Content().Column(col =>
                    {
                        col.Spacing(12);
                        col.Item().Text(eventItem.Title).FontSize(26).SemiBold();
                        col.Item().Text(eventItem.Date.ToString("MMMM dd, yyyy")).FontSize(13).FontColor(Colors.Grey.Darken1);
                    });
                });
            }).GeneratePdf();
        }
    }
}