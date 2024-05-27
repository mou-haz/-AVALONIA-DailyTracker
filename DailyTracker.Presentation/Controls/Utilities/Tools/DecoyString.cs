namespace DailyTracker;

public sealed class DecoyString
{
    public DecoyString(string text) => Text = text;

    public string Text { get; set; }
    
    public string Initials
    {
        get
        {
            var shouldAdd = true;
            var initials = new List<char>();

            foreach (var letter in Text)
            {
                if (shouldAdd)
                {
                    if (char.IsLetterOrDigit(letter))
                    {
                        initials.Add(letter);
                        shouldAdd = false;
                    }
                    else
                    {
                        continue;
                    }
                }
                else if (!char.IsLetterOrDigit(letter))
                {
                    shouldAdd = true;
                }
                else
                {
                    continue;
                }
            }

            if (initials.Count == 0)
            {
                return string.Empty;
            }
            else if (initials.Count > 3)
            {
                return string.Empty + initials.First() + initials[1] + initials.Last();
            }
            else
            {
                return string.Empty + string.Join("", initials);
            }
        }
    }
}
