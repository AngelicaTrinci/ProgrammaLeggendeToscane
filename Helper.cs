using System.Text;
using System.Text.RegularExpressions;

namespace ProgrammaLeggendeToscane
{
    public class Helper
    {
        public static string NormalizzaNome(string valore)
        {
            return Regex.Replace(valore.Trim(), @"\s+", " ")
                .Normalize(NormalizationForm.FormC);
        }
    }
}
