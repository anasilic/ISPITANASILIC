using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ISPITANASILIC
{
    public static class Admin
    {
        public static void SaveCandidate(string candidate)
        {
            StreamWriter sw = new StreamWriter("kandidati.txt", true);
            sw.WriteLine(candidate);
            sw.Close();
        }
        public static List<string> GetCandidates()
        {
            List<string> candidates = new List<string>();
            if (File.Exists("kandidati.txt"))
            {
                StreamReader sr = new StreamReader("kandidati.txt");
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    candidates.Add(line);
                }
                sr.Close();
            }
            return candidates;
        }
        public static List<string> LoadCandidates()
        {
            List<string> candidates = new List<string>();
            StreamReader sr = new StreamReader("kandidati.txt");
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 2)
                {
                    candidates.Add(parts[0] + " " + parts[1]);

                }
                sr.Close();
                return candidates;
            }
        }

            public static List <string> GetCandidateNames()
            {
                List<string> names = new List<string>();
                StreamReader sr = new StreamReader("kandidati.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');
                    if (parts.Length >= 2)
                    {
                        names.Add(parts[0] + " " + parts[1]);
                    }
                }
                sr.Close();
                return names;

        }
        public static List <string> GetCandidateScores()
        {
            List<string> scores = new List<string>();
            StreamReader sr = new StreamReader("kandidati.txt");
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 3)
                {
                    scores.Add(parts[2]);
                }
            }
            sr.Close();
            return scores;
        }
    }
}
