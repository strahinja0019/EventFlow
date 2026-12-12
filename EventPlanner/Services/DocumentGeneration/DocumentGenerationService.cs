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

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {

            return _documentFactory.CreateGenerator(documentType).Generate(eventItem,
                                                                                    (layout==null? null :
                                                                                    (layout == "Minimal"? new MinimalLayoutStrategy():
                                                                                    (layout=="Professional"? new ProfessionalLayoutStrategy():
                                                                                    (layout=="Conference"? new ConferenceLayoutStrategy():
                                                                                    null
                                                                                    )))
                                                                                    )
                                                                          );
        }
    }
}