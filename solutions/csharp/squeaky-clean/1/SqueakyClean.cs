using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder();
        bool afterHyphen = false;

        foreach (char c in identifier)
        {
            if (c == ' ') {
                sb.Append('_');
            }
            else if (char.IsControl(c)) {
                sb.Append("CTRL");
            }
            else if (c == '-'){
                afterHyphen = true;
                continue;
            }
            else if (!char.IsLetter(c) || c is >= 'α' and <= 'ω') {
                continue;
            }
            else if (afterHyphen) {
                sb.Append(char.ToUpper(c));
                afterHyphen = false;
            }
            else {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}
