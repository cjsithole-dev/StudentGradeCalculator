using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    public class CStudent
    {
        // Data Fields
        private string name;
        private List<int> testScores;

        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Default constructor
        public CStudent()
        {
            testScores = new List<int>();
        }

        // Add test score to the list
        public void AddTestScore(int score)
        {
            testScores.Add(score);
        }

        // Calculate average score
        public double CalculateAverageScore()
        {
            if (testScores.Count == 0)
                return 0;

            int total = 0;
            foreach (int s in testScores)
            {
                total += s;
            }

            return (double)total / testScores.Count;
        }
    }
}
