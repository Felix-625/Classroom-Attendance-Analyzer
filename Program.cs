using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassroomAttendanceAnalyzer
{
    class Attendance
    {
        public string StudentName { get; set; }
        public List<int> Records { get; set; } // 1 = Present, 0 = Absent

        public Attendance(string name, string recordString)
        {
            StudentName = name;

            // Accept "101YNY" etc. → normalize to 1/0
            Records = new List<int>();
            foreach (char c in recordString)
            {
                if (c == '1' || c == 'Y' || c == 'y')
                    Records.Add(1);
                else if (c == '0' || c == 'N' || c == 'n')
                    Records.Add(0);
                else
                    throw new ArgumentException("Invalid character in record. Use 1/0 or Y/N.");
            }

            if (Records.Count != 30)
                throw new ArgumentException("Attendance record must be exactly 30 days.");
        }

        // Compute longest streak of presence
        public int Streak()
        {
            int maxStreak = 0, current = 0;
            foreach (var day in Records)
            {
                if (day == 1)
                {
                    current++;
                    maxStreak = Math.Max(maxStreak, current);
                }
                else
                {
                    current = 0;
                }
            }
            return maxStreak;
        }

        // Absence rate (%)
        public double AbsenceRate()
        {
            int absences = Records.Count(r => r == 0);
            return absences * 100.0 / Records.Count;
        }

        // Flag if absence too high or streak too low
        public bool IsDefaulter(double maxAbsenceRate, int minStreak)
        {
            return AbsenceRate() > maxAbsenceRate || Streak() < minStreak;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Parameters
            double maxAbsenceRate = 25.0; // %
            int minStreak = 3;           // days

            // Sample students (30 days each)
            List<Attendance> students = new List<Attendance>
            {
                new Attendance("Alice", "111111111111111111111111111111"),
                new Attendance("Bob",   "100100100100100100100100100100"),
                new Attendance("Charlie","111110000011111000001111100000")
            };

            Console.WriteLine("Classroom Attendance Analysis:\n");
            foreach (var s in students)
            {
                Console.WriteLine($"Student: {s.StudentName}");
                Console.WriteLine($" Longest Streak: {s.Streak()} days");
                Console.WriteLine($" Absence Rate: {s.AbsenceRate():F1}%");
                Console.WriteLine($" Defaulter? {(s.IsDefaulter(maxAbsenceRate, minStreak) ? "YES" : "NO")}\n");
            }
        }
    }
}

