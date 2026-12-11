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