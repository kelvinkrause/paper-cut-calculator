
namespace PaperCutCalculator.Domain.Services
{
    public class PaperCutCalculatorService : IPaperCutCalculatorService
    {
        public (int SheetsPerLargePaper, int RequiredLargePapers) CalculateAsync(
            double largeWidth, 
            double largeHeight, 
            double sheetWidth, 
            double sheetHeight, 
            int desiredSheets)
        {
            int withoutRotation =
                (int)(largeWidth / sheetWidth) *
                (int)(largeHeight / sheetHeight);

            int withRotation =
                (int)(largeWidth / sheetHeight) *
                (int)(largeHeight / sheetWidth);

            int sheetsPerPaper = Math.Max(withoutRotation, withRotation);

            int requiredPapers = (int)Math.Ceiling(
                (double)desiredSheets / sheetsPerPaper
            );

            return (sheetsPerPaper, requiredPapers);
        }
    }
}
