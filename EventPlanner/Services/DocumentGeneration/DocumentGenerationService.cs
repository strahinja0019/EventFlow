using Common.Models;
using EventPlanner.Services.DocumentGeneration.Implementations;
using EventPlanner.Services.DocumentStorage.Interface;
using EventPlanner.Services.PosterLayouts.Implementations;
using EventPlanner.Services.PosterLayouts.Interface;
using Microsoft.AspNetCore.Rewrite;

namespace EventPlanner.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        EventDocumentFactory _documentFactory;
        IDocumentStorage _documentStorage;
        public DocumentGenerationService(EventDocumentFactory documentFactory, IDocumentStorage documentStorage)
        {
            _documentFactory = documentFactory;
            _documentStorage = documentStorage;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.UploadDocument(pdfBytes, fileName);
        }

        //Generates the requested PDF document. This method will be implemented in Task 4 using the Factory and Strategy patterns.
        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            //I would have implemented this whole thing differently but since it says in the task 4 b to choose the layout here.


            //Anyways, i found this on StackOverflow and it seems like a good way to implement this, so i will use it.
            /*
            IShape shape = choice switch
            {
                "circle" => new Circle(5),
                "square" => new Square(4),
                _ => throw new ArgumentException("Unknown shape")
            };
            shape.Draw();
            */




            IDocumentGenerator documentGenerator = _documentFactory.CreateGenerator(documentType);


            if (documentGenerator is ProgrammeGenerator pg)
            {
                return pg.Generate(eventItem);
            }
            else
            {
                IPosterLayoutStrategy posterLayoutStrategy = layout?.ToLower() switch
                {
                    "minimal" => new MinimalLayoutStrategy(),
                    "professional" => new ProfessionalLayoutStrategy(),
                    "conference" => new ConferenceLayoutStrategy(),
                    _ => throw new ArgumentException("Wrong layout parameter")
                };
                return documentGenerator.Generate(eventItem, posterLayoutStrategy);
            }
        }
    }
}