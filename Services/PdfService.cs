using MyBackendApp.Dto;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace MyBackendApp.Services
{
    public class PdfService:IPdfService
    {
        public Task<byte[]> GenerateVoterPdf(IEnumerable<VoterDTO> voters)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);

                    page.Header().Text("Voter List").FontSize(20).SemiBold();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(200);
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().BorderBottom(1).Text("Full Name");
                            header.Cell().BorderBottom(1).Text("Email");
                        });

                        foreach (var voter in voters)
                        {
                            table.Cell().Text(voter.FullName);
                            table.Cell().Text(voter.Email);
                        }
                    });
                });
            });
            return  Task.FromResult(document.GeneratePdf());
        }
    }
}
