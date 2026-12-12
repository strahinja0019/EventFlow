using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventPlanner.Services.PosterLayouts.Implementations
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken4));

                    // Bold conference header band with structured schedule/meta blocks
                    page.Content().Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Background(Colors.Blue.Darken3).Padding(22).Column(head =>
                        {
                            head.Spacing(6);
                            head.Item().Text("CONFERENCE  //  " + eventItem.Category).FontSize(10).SemiBold().FontColor(Colors.LightBlue.Lighten3);
                            head.Item().Text(eventItem.Title).FontSize(28).Bold().FontColor(Colors.White);
                            head.Item().Text("Hosted by " + eventItem.Organiser).FontSize(12).FontColor(Colors.LightBlue.Lighten4);
                        });

                        col.Item().Background(Colors.Grey.Lighten4).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(14).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("WHEN").FontSize(9).Bold().FontColor(Colors.Blue.Darken2);
                                c.Item().Text(eventItem.Date.ToString("ddd, MMM dd, yyyy · HH:mm")).FontSize(11).SemiBold();
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("WHERE").FontSize(9).Bold().FontColor(Colors.Blue.Darken2);
                                c.Item().Text(eventItem.Venue).FontSize(11).SemiBold();
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("PASSES").FontSize(9).Bold().FontColor(Colors.Blue.Darken2);
                                c.Item().Text(eventItem.TicketPrice.ToString("C") + " · " + eventItem.Capacity + " seats").FontSize(11).SemiBold();
                            });
                        });

                        col.Item().PaddingTop(6).Text("KEYNOTE & SESSION OVERVIEW").FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().BorderLeft(3).BorderColor(Colors.Blue.Darken2).PaddingLeft(12).Text(eventItem.Description).FontSize(11.5f);
                    });
                });
            }).GeneratePdf();
        }
    }
}