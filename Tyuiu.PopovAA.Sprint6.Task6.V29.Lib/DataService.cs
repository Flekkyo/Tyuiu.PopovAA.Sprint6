using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PopovAA.Sprint6.Task6.V29.Lib
{
    public class DataService : ISprint6Task6V29
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";
            string searchLetter = "i";

            char[] delimiters = new char[] { ' ', '\t', ',', '.', '!', '?', ';', ':', '-', '\r', '\n' };

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string word in words)
                    {
                        if (word.ToLower().Contains(searchLetter))
                        {
                            resStr = resStr + " " + word;
                        }
                    }
                }
            }
            return resStr.Trim();
        }
    }
}
