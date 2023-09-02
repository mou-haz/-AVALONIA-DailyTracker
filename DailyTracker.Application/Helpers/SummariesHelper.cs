//using DevExpress.WinUI.Grid;

namespace DailyTracker.Application.ViewModels;

//public static class SummariesHelper
//{
//    public static object HandleSummary(IEnumerable<object> objects, SummaryType summaryType)
//    {
//        try
//        {
//            if (objects.SafeCount() == 0)
//                return 0;

//            return summaryType switch
//            {
//                SummaryType.Sum => Math.Round(objects.Select(_ => Convert.ToDouble(_)).Sum(), 2),
//                SummaryType.Avg => Math.Round(objects.Select(_ => Convert.ToDouble(_)).Average(), 2),
//                SummaryType.Count => objects.Count(),
//                SummaryType.Max => Math.Round(objects.Select(_ => Convert.ToDouble(_)).Max(), 2),
//                SummaryType.Min => Math.Round(objects.Select(_ => Convert.ToDouble(_)).Min(), 2),
//                _ => throw new Exception($"Handle Summary Failed :: UNKNOWN summary type")
//            };
//        }
//        catch (Exception ex)
//        {
//            throw new Exception($"Handle Summary Failed :: {ex.Message}");
//        }
//    }
//}
