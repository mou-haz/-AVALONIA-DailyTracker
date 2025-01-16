namespace DailyTracker.Controls;

public partial class DateTimePicker
{
    private bool isEditFormat;
    private string EditFormat { get; set; } = GetEditFormat(DefaultDisplayFormat);

    private void UpdateEditFormat(string originalFormat)
    {
        var newFormat = GetEditFormat(originalFormat);
        EditFormat = newFormat;
    }

    private static string GetEditFormat(string value)
    {
        var distinct = value.Distinct().ToHashSet();
        var dateParts = new List<string>();
        var timeParts = new List<string>();
        if (distinct.Contains('y'))
        {
            dateParts.Add("yyyy");
        }

        if (distinct.Contains('M'))
        {
            dateParts.Add("MM");
        }

        if (distinct.Contains('d'))
        {
            dateParts.Add("dd");
        }

        if (distinct.Contains('h'))
        {
            timeParts.Add("hh tt");
        }

        if (distinct.Contains('m'))
        {
            timeParts.Add("mm");
        }

        var dateResult = string.Join(" - ", dateParts);
        var timeResult = timeParts.Count > 0 ? " " + string.Join(" : ", timeParts) : string.Empty;
        return dateResult + timeResult;
    }

    private string GetFormat => isEditFormat ? EditFormat : DisplayFormat;

    private string GetAdjustedFormat =>
        GetAdjustedDisplayFormat(isEditFormat ? EditFormat : DisplayFormat, SelectedValue);
}