namespace PapperCutCalculator.Communication.Requests
{
    public class PaperCutRequest
    {
        public double LargeSheetLength { get; set; }
        public double LargeSheetWidth { get; set; }
        public double SmallSheetLength { get; set; }
        public double SmallSheetWidth { get; set; }
        public int DesiredQuantity { get; set; }
    }
}
