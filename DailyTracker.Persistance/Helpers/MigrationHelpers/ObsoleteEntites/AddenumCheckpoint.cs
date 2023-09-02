namespace DailyTracker.Persistance.Migrations;

internal class IdCheckpointsPair
{
    public long Id { get; set; }
    public string chklist { get; set; }
}

internal class AddenumCheckpoint
{
    [System.ComponentModel.DataAnnotations.Key]
    public int id { get; set; }

    public int Todo_id { get; set; }

    public string Name { get; set; }
    public DateTime Check_Startdate { get; set; }
    public DateTime? Check_Donedate { get; set; }
    public DateTime Last_update { get; set; }

    public override string ToString()  //KEY:VALUE.DUE DATE.PAYMENT DATE
    {
        var ChkNm = Encoding.UTF8.GetBytes(Name);
        var tempNm = string.Join("", ChkNm.Select(p => p.ToString("X2")));
        var ChkDt = Encoding.UTF8.GetBytes(Check_Startdate.ToString());
        var tempDt = string.Join("", ChkDt.Select(p => p.ToString("X2")));
        return string.Join(",", new List<string> { id.ToString(), tempNm, tempDt });
    }
}