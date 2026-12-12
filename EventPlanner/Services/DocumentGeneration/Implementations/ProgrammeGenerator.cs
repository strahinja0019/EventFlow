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

        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            ArgumentNullException.ThrowIfNull(eventItem);

            List<Session> sessions = _eventRepository
                .GetAllSessionsForEvent(eventItem)
                .OrderBy(s => s.StartTime)
                .ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken4));

                    page.Content().Column(col =>
                    {
                        col.Spacing(14);

                        // Event Header & Details
                        col.Item().Text(eventItem.Title ?? "Untitled Event").FontSize(26).SemiBold();
                        col.Item().Text(eventItem.Date.ToString("MMMM dd, yyyy · HH:mm"))
                            .FontSize(12)
                            .FontColor(Colors.Grey.Darken1);

                        col.Item().Text(text =>
                        {
                            text.Span("Venue: ").SemiBold();
                            text.Span(eventItem.Venue ?? "TBA");
                            text.Span("   |   ");
                            text.Span("Organiser: ").SemiBold();
                            text.Span(eventItem.Organiser ?? "TBA");
                            text.Span("   |   ");
                            text.Span("Category: ").SemiBold();
                            text.Span(eventItem.Category ?? "Uncategorised");
                        });

                        col.Item().Text(text =>
                        {
                            text.Span("Ticket Price: ").SemiBold();
                            text.Span(eventItem.TicketPrice == 0 ? "Free" : eventItem.TicketPrice.ToString("C"));
                            text.Span("   |   ");
                            text.Span("Capacity: ").SemiBold();
                            text.Span($"{eventItem.Capacity} spots");
                        });

                        if (!string.IsNullOrWhiteSpace(eventItem.Description))
                        {
                            col.Item().Text(eventItem.Description).FontSize(11);
                        }

                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Sessions Section
                        col.Item().Text($"Sessions ({sessions.Count})").FontSize(18).SemiBold();

                        if (sessions.Count == 0)
                        {
                            col.Item().Text("No sessions scheduled for this event.")
                                .Italic()
                                .FontColor(Colors.Grey.Darken1);
                        }
                        else
                        {
                            foreach (var session in sessions)
                            {
                                col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(sCol =>
                                {
                                    sCol.Spacing(3);
                                    sCol.Item().Text(session.Title ?? "Untitled Session").FontSize(13).SemiBold();
                                    sCol.Item().Text(
                                        $"{session.StartTime:HH:mm} - {session.EndTime:HH:mm}  |  Speaker: {session.Speaker}  |  Room: {session.Room}")
                                        .FontSize(10.5f)
                                        .FontColor(Colors.Grey.Darken2);
                                });
                            }
                        }
                    });
                });
            }).GeneratePdf();
        }
    }
}