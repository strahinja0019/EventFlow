using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventPlanner.Services.PosterLayouts.Implementations
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Grey.Darken4));

                    // Centered minimalist poster layout
                    page.Content().Column(col =>
                    {
                        col.Spacing(14);

                        col.Item().AlignCenter().Text(eventItem.Category).FontSize(11).FontColor(Colors.Grey.Darken1);
                        col.Item().AlignCenter().Text(eventItem.Title).FontSize(30).SemiBold();
                        col.Item().AlignCenter().Text(eventItem.Date.ToString("MMMM dd, yyyy · HH:mm")).FontSize(13).FontColor(Colors.Grey.Darken1);
                        col.Item().AlignCenter().Text(eventItem.Venue).FontSize(12);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().PaddingTop(8).AlignCenter().Text(eventItem.Description).FontSize(12);
                        col.Item().PaddingTop(14).AlignCenter().Text("Organised by " + eventItem.Organiser).FontSize(11).FontColor(Colors.Grey.Darken1);
                        col.Item().AlignCenter().Text("Price: " + eventItem.TicketPrice.ToString("C") + "  |  Capacity: " + eventItem.Capacity).FontSize(11).FontColor(Colors.Grey.Darken1);
                    });
                });
            }).GeneratePdf();
        }
    }
}