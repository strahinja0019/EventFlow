using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventPlanner.Services.PosterLayouts.Implementations
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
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
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken4));

                    // Clean executive/corporate poster layout with structured grid cells
                    page.Content().Column(col =>
                    {
                        col.Spacing(14);

                        col.Item().Text(eventItem.Category).FontSize(10).SemiBold().FontColor(Colors.Grey.Darken1);
                        col.Item().Text(eventItem.Title).FontSize(28).Bold().FontColor(Colors.Grey.Darken4);
                        col.Item().Text("Presented by " + eventItem.Organiser).FontSize(12).FontColor(Colors.Grey.Darken2);
                        col.Item().LineHorizontal(1.5f).LineColor(Colors.Grey.Darken3);

                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Cell().BorderRight(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                            {
                                c.Item().Text("DATE & TIME").FontSize(9).SemiBold().FontColor(Colors.Grey.Darken1);
                                c.Item().PaddingTop(4).Text(eventItem.Date.ToString("MMM dd, yyyy · HH:mm")).FontSize(11).SemiBold();
                            });

                            table.Cell().BorderRight(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                            {
                                c.Item().Text("VENUE").FontSize(9).SemiBold().FontColor(Colors.Grey.Darken1);
                                c.Item().PaddingTop(4).Text(eventItem.Venue).FontSize(11).SemiBold();
                            });

                            table.Cell().Padding(12).Column(c =>
                            {
                                c.Item().Text("ADMISSION & CAPACITY").FontSize(9).SemiBold().FontColor(Colors.Grey.Darken1);
                                c.Item().PaddingTop(4).Text(eventItem.TicketPrice.ToString("C") + " · " + eventItem.Capacity + " spots").FontSize(11).SemiBold();
                            });
                        });

                        col.Item().PaddingTop(6).Text("EVENT OVERVIEW").FontSize(10).SemiBold().FontColor(Colors.Grey.Darken1);
                        col.Item().Text(eventItem.Description).FontSize(11.5f);
                    });
                });
            }).GeneratePdf();
        }
    }
}