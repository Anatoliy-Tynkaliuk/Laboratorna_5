using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace LabArraysTiming
{
    public class TestCollections
    {
        private readonly List<Team> _teamList;
        private readonly List<string> _stringList;
        private readonly Dictionary<Team, ResearchTeam> _teamDictionary;
        private readonly Dictionary<string, ResearchTeam> _stringDictionary;

        private readonly ImmutableList<Team> _immutableTeamList;
        private readonly ImmutableList<string> _immutableStringList;
        private readonly ImmutableDictionary<Team, ResearchTeam> _immutableTeamDictionary;
        private readonly ImmutableDictionary<string, ResearchTeam> _immutableStringDictionary;

        private readonly SortedList<Team, ResearchTeam> _sortedTeamListDictionary;
        private readonly SortedList<string, ResearchTeam> _sortedStringListDictionary;
        private readonly SortedDictionary<Team, ResearchTeam> _sortedTeamDictionary;
        private readonly SortedDictionary<string, ResearchTeam> _sortedStringDictionary;

        public static ResearchTeam GenerateElement(int index)
        {
            ResearchTeam researchTeam = new ResearchTeam(
                $"Тема {index}",
                $"Організація {index}",
                index + 1,
                (TimeFrame)(index % 3)
            );

            Person p1 = new Person($"Ім'я{index}_1", $"Прізвище{index}_1", new DateTime(1990 + index % 20, 1, 1));
            Person p2 = new Person($"Ім'я{index}_2", $"Прізвище{index}_2", new DateTime(1991 + index % 20, 2, 2));

            researchTeam.AddMembers(p1, p2);

            researchTeam.AddPapers(
                new Paper($"Публікація {index}_1", p1, new DateTime(2020 + index % 5, 1, 10)),
                new Paper($"Публікація {index}_2", p2, new DateTime(2021 + index % 5, 2, 15))
            );

            return researchTeam;
        }

        public TestCollections(int count)
        {
            _teamList = new List<Team>();
            _stringList = new List<string>();
            _teamDictionary = new Dictionary<Team, ResearchTeam>();
            _stringDictionary = new Dictionary<string, ResearchTeam>();

            List<Team> tempTeamList = new List<Team>();
            List<string> tempStringList = new List<string>();
            Dictionary<Team, ResearchTeam> tempTeamDictionary = new Dictionary<Team, ResearchTeam>();
            Dictionary<string, ResearchTeam> tempStringDictionary = new Dictionary<string, ResearchTeam>();

            _sortedTeamListDictionary = new SortedList<Team, ResearchTeam>();
            _sortedStringListDictionary = new SortedList<string, ResearchTeam>();
            _sortedTeamDictionary = new SortedDictionary<Team, ResearchTeam>();
            _sortedStringDictionary = new SortedDictionary<string, ResearchTeam>();

            for (int i = 0; i < count; i++)
            {
                ResearchTeam value = GenerateElement(i);
                Team teamKey = value.Team;
                string stringKey = teamKey.ToString();

                _teamList.Add(teamKey);
                _stringList.Add(stringKey);
                _teamDictionary.Add(teamKey, value);
                _stringDictionary.Add(stringKey, value);

                tempTeamList.Add(teamKey);
                tempStringList.Add(stringKey);
                tempTeamDictionary.Add(teamKey, value);
                tempStringDictionary.Add(stringKey, value);

                _sortedTeamListDictionary.Add(teamKey, value);
                _sortedStringListDictionary.Add(stringKey, value);
                _sortedTeamDictionary.Add(teamKey, value);
                _sortedStringDictionary.Add(stringKey, value);
            }

            _immutableTeamList = tempTeamList.ToImmutableList();
            _immutableStringList = tempStringList.ToImmutableList();
            _immutableTeamDictionary = tempTeamDictionary.ToImmutableDictionary();
            _immutableStringDictionary = tempStringDictionary.ToImmutableDictionary();
        }

        public void MeasureSearchTime()
        {
            if (_teamList.Count == 0)
            {
                Console.WriteLine("Колекції порожні.");
                return;
            }

            int middleIndex = _teamList.Count / 2;

            ResearchTeam firstValue = GenerateElement(0);
            ResearchTeam middleValue = GenerateElement(middleIndex);
            ResearchTeam lastValue = GenerateElement(_teamList.Count - 1);

            Team firstTeam = firstValue;
            Team middleTeam = middleValue;
            Team lastTeam = lastValue;

            string firstString = firstTeam.ToString();
            string middleString = middleTeam.ToString();
            string lastString = lastTeam.ToString();

            ResearchTeam absentResearchTeam = GenerateElement(_teamList.Count + 10000);
            Team absentTeam = absentResearchTeam.Team;
            string absentString = absentTeam.ToString();

            Console.WriteLine();
            Console.WriteLine("Порівняння STANDARD vs IMMUTABLE vs SORTED ");
            Console.WriteLine();

            PrintCase("Перший елемент", firstTeam, firstString, firstValue);
            PrintCase("Центральний елемент", middleTeam, middleString, middleValue);
            PrintCase("Останній елемент", lastTeam, lastString, lastValue);
            PrintCase("Елемент, що не входить у колекцію", absentTeam, absentString, absentResearchTeam);
        }

        private void PrintCase(string caseName, Team teamKey, string stringKey, ResearchTeam value)
        {
            
            Console.WriteLine($" {caseName}");

            double stdListTeamContains = MeasureMilliseconds(() => _teamList.Contains(teamKey));
            double stdListStringContains = MeasureMilliseconds(() => _stringList.Contains(stringKey));
            double stdDictTeamContainsKey = MeasureMilliseconds(() => _teamDictionary.ContainsKey(teamKey));
            double stdDictStringContainsKey = MeasureMilliseconds(() => _stringDictionary.ContainsKey(stringKey));
            double stdDictTeamContainsValue = MeasureMilliseconds(() => _teamDictionary.ContainsValue(value));
            double stdDictStringContainsValue = MeasureMilliseconds(() => _stringDictionary.ContainsValue(value));

            double immListTeamContains = MeasureMilliseconds(() => _immutableTeamList.Contains(teamKey));
            double immListStringContains = MeasureMilliseconds(() => _immutableStringList.Contains(stringKey));
            double immDictTeamContainsKey = MeasureMilliseconds(() => _immutableTeamDictionary.ContainsKey(teamKey));
            double immDictStringContainsKey = MeasureMilliseconds(() => _immutableStringDictionary.ContainsKey(stringKey));
            double immDictTeamContainsValue = MeasureMilliseconds(() => _immutableTeamDictionary.Values.Contains(value));
            double immDictStringContainsValue = MeasureMilliseconds(() => _immutableStringDictionary.Values.Contains(value));

            double sortedListTeamContainsKey = MeasureMilliseconds(() => _sortedTeamListDictionary.ContainsKey(teamKey));
            double sortedListStringContainsKey = MeasureMilliseconds(() => _sortedStringListDictionary.ContainsKey(stringKey));
            double sortedListTeamContainsValue = MeasureMilliseconds(() => _sortedTeamListDictionary.ContainsValue(value));
            double sortedListStringContainsValue = MeasureMilliseconds(() => _sortedStringListDictionary.ContainsValue(value));

            double sortedDictTeamContainsKey = MeasureMilliseconds(() => _sortedTeamDictionary.ContainsKey(teamKey));
            double sortedDictStringContainsKey = MeasureMilliseconds(() => _sortedStringDictionary.ContainsKey(stringKey));
            double sortedDictTeamContainsValue = MeasureMilliseconds(() => _sortedTeamDictionary.Values.Contains(value));
            double sortedDictStringContainsValue = MeasureMilliseconds(() => _sortedStringDictionary.Values.Contains(value));

            Console.WriteLine("STANDARD:");
            Console.WriteLine($"{"List<Team>.Contains"} : {stdListTeamContains:F6} ms");
            Console.WriteLine($"{"List<string>.Contains"} : {stdListStringContains:F6} ms");
            Console.WriteLine($"{"Dictionary<Team, ResearchTeam>.ContainsKey"} : {stdDictTeamContainsKey:F6} ms");
            Console.WriteLine($"{"Dictionary<string, ResearchTeam>.ContainsKey"} : {stdDictStringContainsKey:F6} ms");
            Console.WriteLine($"{"Dictionary<Team, ResearchTeam>.ContainsValue"} : {stdDictTeamContainsValue:F6} ms");
            Console.WriteLine($"{"Dictionary<string, ResearchTeam>.ContainsValue"} : {stdDictStringContainsValue:F6} ms");
            Console.WriteLine();

            Console.WriteLine("IMMUTABLE:");
            Console.WriteLine($"{"ImmutableList<Team>.Contains"} : {immListTeamContains:F6} ms");
            Console.WriteLine($"{"ImmutableList<string>.Contains"} : {immListStringContains:F6} ms");
            Console.WriteLine($"{"ImmutableDictionary<Team, ResearchTeam>.ContainsKey"} : {immDictTeamContainsKey:F6} ms");
            Console.WriteLine($"{"ImmutableDictionary<string, ResearchTeam>.ContainsKey"} : {immDictStringContainsKey:F6} ms");
            Console.WriteLine($"{"ImmutableDictionary<Team, ResearchTeam>.Values.Contains"} : {immDictTeamContainsValue:F6} ms");
            Console.WriteLine($"{"ImmutableDictionary<string, ResearchTeam>.Values.Contains"} : {immDictStringContainsValue:F6} ms");
            Console.WriteLine();

            Console.WriteLine("SORTED:");
            Console.WriteLine($"{"SortedList<Team, ResearchTeam>.ContainsKey"} : {sortedListTeamContainsKey:F6} ms");
            Console.WriteLine($"{"SortedList<string, ResearchTeam>.ContainsKey"} : {sortedListStringContainsKey:F6} ms");
            Console.WriteLine($"{"SortedList<Team, ResearchTeam>.ContainsValue"} : {sortedListTeamContainsValue:F6} ms");
            Console.WriteLine($"{"SortedList<string, ResearchTeam>.ContainsValue"} : {sortedListStringContainsValue:F6} ms");
            Console.WriteLine($"{"SortedDictionary<Team, ResearchTeam>.ContainsKey"} : {sortedDictTeamContainsKey:F6} ms");
            Console.WriteLine($"{"SortedDictionary<string, ResearchTeam>.ContainsKey"} : {sortedDictStringContainsKey:F6} ms");
            Console.WriteLine($"{"SortedDictionary<Team, ResearchTeam>.Values.Contains"} : {sortedDictTeamContainsValue:F6} ms");
            Console.WriteLine($"{"SortedDictionary<string, ResearchTeam>.Values.Contains"} : {sortedDictStringContainsValue:F6} ms");
            Console.WriteLine();
        }

        private double MeasureMilliseconds(Action action)
        {
            const int repeats = 1000;

            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < repeats; i++)
                action();

            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }
    }
}