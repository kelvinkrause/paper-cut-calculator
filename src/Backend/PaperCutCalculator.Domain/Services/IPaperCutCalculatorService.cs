namespace PaperCutCalculator.Domain.Services
{
    public interface IPaperCutCalculatorService
    {
        (int SheetsPerLargePaper, int RequiredLargePapers) CalculateAsync(
            double largeWidth,
            double largeHeight,
            double sheetWidth,
            double sheetHeight,
            int desiredSheets);
    }
}
