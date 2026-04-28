using System;
using System.Collections.Generic;

namespace LabArraysTiming
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("1.Перевірка Equals, ==, !=, GetHashCode для Team");
            Team team1 = new Team("CHNU Research Center", 2024);
            Team team2 = new Team("CHNU Research Center", 2024);

            Console.WriteLine($"ReferenceEquals(team1, team2): {ReferenceEquals(team1, team2)}");
            Console.WriteLine($"team1 == team2: {team1 == team2}");
            Console.WriteLine($"team1 != team2: {team1 != team2}");
            Console.WriteLine($"team1.Equals(team2): {team1.Equals(team2)}");
            Console.WriteLine($"team1.GetHashCode(): {team1.GetHashCode()}");
            Console.WriteLine($"team2.GetHashCode(): {team2.GetHashCode()}");
            Console.WriteLine();

            Console.WriteLine("2.Перевірка виключення для некоректного RegistrationNumber");
            try
            {
                Team wrongTeam = new Team
                {
                    Name = "Wrong Team",
                    RegistrationNumber = -10
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            Console.WriteLine();

            Console.WriteLine("3. Створення ResearchTeam, додавання учасників та публікацій");
            ResearchTeam researchTeam = new ResearchTeam("Machine Learning", "CHNU Research Center", 2024, TimeFrame.TwoYears);

            Person p1 = new Person("Анатолій", "Тинкалюк", new DateTime(2006, 5, 10));
            Person p2 = new Person("Віктор", "Кубаш", new DateTime(2006, 3, 12));
            Person p3 = new Person("Ігор", "Глушко", new DateTime(1999, 8, 25));
            Person p4 = new Person("Олег", "Михайлюк", new DateTime(1995, 11, 3));

            researchTeam.AddMembers(p1, p2, p3, p4);

            researchTeam.AddPapers(
                new Paper("Data Science in Education", p1, new DateTime(2024, 6, 15)),
                new Paper("Data Science in Medicine", p2, new DateTime(2025, 2, 10)),
                new Paper("Data Science in Nature", p1, new DateTime(2025, 12, 20)),
                new Paper("Modern Research Methods", p3, new DateTime(2023, 10, 5))
            );

            Console.WriteLine(researchTeam);
            Console.WriteLine("ToShortString:");
            Console.WriteLine(researchTeam.ToShortString());
            Console.WriteLine();

            Console.WriteLine("4.Властивість Team для об'єкта ResearchTeam");
            Console.WriteLine(researchTeam.Team);
            Console.WriteLine();

            Console.WriteLine("5.DeepCopy");
            ResearchTeam copy = (ResearchTeam)researchTeam.DeepCopy();

            researchTeam.ResearchTopic = "Changed Topic";
            researchTeam.Name = "Changed Organization";
            researchTeam.Members[0].BirthYear = 2010;
            researchTeam.Papers[0].Title = "Changed Paper Title";

            Console.WriteLine("Оригінал після змін:");
            Console.WriteLine(researchTeam);

            Console.WriteLine("Копія після змін оригіналу:");
            Console.WriteLine(copy);
            Console.WriteLine();

            Console.WriteLine("6.Учасники проекту, які не мають публікацій");
            foreach (Person person in researchTeam.GetMembersWithoutPublications())
                Console.WriteLine(person);
            Console.WriteLine();

            Console.WriteLine("7.Публікації за останні 2 роки");
            foreach (Paper paper in researchTeam.GetRecentPublications(2))
                Console.WriteLine(paper);
            Console.WriteLine();

            Console.WriteLine("8.foreach по ResearchTeam (учасники з публікаціями)");
            foreach (Person person in researchTeam)
                Console.WriteLine(person);
            Console.WriteLine();

            Console.WriteLine("9.Учасники, що мають більше однієї публікації");
            foreach (Person person in researchTeam.GetMembersWithMultiplePublications())
                Console.WriteLine(person);
            Console.WriteLine();

            Console.WriteLine("10.Публікації за останній рік");
            foreach (Paper paper in researchTeam.GetPublicationsLastYear())
                Console.WriteLine(paper);
            Console.WriteLine();

            Console.WriteLine("Лабораторна робота 3");
            Console.WriteLine();

            ResearchTeamCollection collection = new ResearchTeamCollection();
            collection.AddDefaults();

            Console.WriteLine("1.Початкова колекція ResearchTeamCollection:");
            Console.WriteLine(collection);

            Console.WriteLine("2.Короткий список:");
            Console.WriteLine(collection.ToShortList());

            Console.WriteLine("3.Сортування за номером реєстрації:");
            collection.SortByRegistrationNumber();
            Console.WriteLine(collection.ToShortList());

            Console.WriteLine("4.Сортування за назвою теми дослідження:");
            collection.SortByResearchTopic();
            Console.WriteLine(collection.ToShortList());

            Console.WriteLine("5.Сортування за кількістю публікацій:");
            collection.SortByPublicationsCount();
            Console.WriteLine(collection.ToShortList());

            Console.WriteLine("6.Мінімальний номер реєстрації:");
            Console.WriteLine(collection.MinRegistrationNumber);
            Console.WriteLine();

            Console.WriteLine("7.Проекти з тривалістю досліджень TimeFrame.TwoYears:");
            foreach (ResearchTeam rt in collection.TwoYearsResearch)
                Console.WriteLine(rt.ToShortString());
            Console.WriteLine();

            Console.WriteLine("8.NGroup(2) — елементи з двома учасниками:");
            List<ResearchTeam> groupedByMembers = collection.NGroup(2);
            foreach (ResearchTeam rt in groupedByMembers)
                Console.WriteLine(rt.ToShortString());
            Console.WriteLine();

            Console.WriteLine("9.Групування за кількістю публікацій:");
            foreach (var group in collection.GroupByPublicationsCount())
            {
                Console.WriteLine($"Кількість публікацій: {group.Key}");
                foreach (ResearchTeam rt in group)
                    Console.WriteLine(rt.ToShortString());
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Лабораторна робота 5");
            Console.WriteLine();

            ResearchTeamCollection collection1 = new ResearchTeamCollection("Перша колекція");
            ResearchTeamCollection collection2 = new ResearchTeamCollection("Друга колекція");

            TeamsJournal journal1 = new TeamsJournal();
            TeamsJournal journal2 = new TeamsJournal();

            collection1.ResearchTeamAdded += journal1.ResearchTeamChanged;
            collection1.ResearchTeamInserted += journal1.ResearchTeamChanged;

            collection1.ResearchTeamAdded += journal2.ResearchTeamChanged;
            collection1.ResearchTeamInserted += journal2.ResearchTeamChanged;
            collection2.ResearchTeamAdded += journal2.ResearchTeamChanged;
            collection2.ResearchTeamInserted += journal2.ResearchTeamChanged;

            collection1.AddDefaults();

            ResearchTeam newTeam1 = new ResearchTeam("Math Systems", "CHNU", 777, TimeFrame.TwoYears);
            newTeam1.AddMembers(new Person("Іван", "Петренко", new DateTime(2000, 1, 1)));
            newTeam1.AddPapers(new Paper("Math Paper", newTeam1.Members[0], new DateTime(2025, 5, 10)));

            collection1.InsertAt(1, newTeam1);

            ResearchTeam newTeam2 = new ResearchTeam("Networks", "CHNU", 888, TimeFrame.Year);
            newTeam2.AddMembers(new Person("Марко", "Іванюк", new DateTime(2001, 2, 2)));
            newTeam2.AddPapers(new Paper("Networks Paper", newTeam2.Members[0], new DateTime(2024, 6, 1)));

            collection1.InsertAt(100, newTeam2); 
           

    
            ResearchTeam newTeam3 = new ResearchTeam("Security", "CHNU", 999, TimeFrame.Long);
            newTeam3.AddMembers(new Person("Олена", "Кравчук", new DateTime(1999, 3, 3)));
            newTeam3.AddPapers(new Paper("Security Paper", newTeam3.Members[0], new DateTime(2023, 9, 15)));

            collection2.AddResearchTeams(newTeam3);

            ResearchTeam newTeam4 = new ResearchTeam("Databases", "CHNU", 1000, TimeFrame.TwoYears);
            newTeam4.AddMembers(new Person("Софія", "Мельник", new DateTime(2002, 4, 4)));
            newTeam4.AddPapers(new Paper("Databases Paper", newTeam4.Members[0], new DateTime(2025, 1, 20)));

            collection2.InsertAt(0, newTeam4);

            Console.WriteLine("journal1:");
            Console.WriteLine(journal1);
            Console.WriteLine();

            Console.WriteLine("journal2:");
            Console.WriteLine(journal2);
            Console.WriteLine();

            int count;
            while (true)
            {
                Console.Write("Введіть кількість елементів для TestCollections: ");
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out count))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.\n");
                    continue;
                }

                if (count <= 0)
                {
                    Console.WriteLine("Помилка: число повинно бути більше 0.\n");
                    continue;
                }

                break;
            }

            TestCollections testCollections = new TestCollections(count);
            testCollections.MeasureSearchTime();

            Console.WriteLine();
            Console.WriteLine("Вимірювання часу для масивів:");

            int nRows, nCols;

            while (true)
            {
                Console.WriteLine("Введіть nRows і nColumns (для масивів Paper).");
                Console.WriteLine("Розділювачі: пробіл , ; : таб");
                Console.Write("Наприклад: 500,600 або 500 600 : ");

                string input = Console.ReadLine() ?? "";
                char[] separators = { ' ', ',', ';', ':', '\t' };
                string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                {
                    Console.WriteLine("Потрібно ввести два числа!\n");
                    continue;
                }

                bool ok1 = int.TryParse(parts[0], out nRows);
                bool ok2 = int.TryParse(parts[1], out nCols);

                if (!ok1 || !ok2)
                {
                    Console.WriteLine("Введені значення не є числами!\n");
                    continue;
                }

                if (nRows <= 0 || nCols <= 0)
                {
                    Console.WriteLine("Числа повинні бути більше 0!\n");
                    continue;
                }

                long nAllLong = (long)nRows * nCols;
                if (nAllLong > int.MaxValue)
                {
                    Console.WriteLine("Занадто великі числа. Введіть менші числа.\n");
                    continue;
                }

                break;
            }

            int nAll = nRows * nCols;

            Paper[] oneD = new Paper[nAll];
            for (int i = 0; i < nAll; i++)
                oneD[i] = new Paper();

            Paper[,] rect2D = new Paper[nRows, nCols];
            for (int r = 0; r < nRows; r++)
                for (int c = 0; c < nCols; c++)
                    rect2D[r, c] = new Paper();

            Paper[][] jaggedEqual = new Paper[nRows][];
            for (int r = 0; r < nRows; r++)
            {
                jaggedEqual[r] = new Paper[nCols];
                for (int c = 0; c < nCols; c++)
                    jaggedEqual[r][c] = new Paper();
            }

            int jR = 0;
            int jTotal = 0;

            do
            {
                jR++;
                jTotal += jR;
            }
            while (jTotal < nAll);

            Paper[][] dynamicJaggedArray = new Paper[jR][];
            for (int r = 0; r < jR - 1; r++)
            {
                dynamicJaggedArray[r] = new Paper[r + 1];
                for (int c = 0; c < dynamicJaggedArray[r].Length; c++)
                    dynamicJaggedArray[r][c] = new Paper();
            }

            int lastRowLength = jR - (jTotal - nAll);
            dynamicJaggedArray[jR - 1] = new Paper[lastRowLength];

            for (int c = 0; c < lastRowLength; c++)
                dynamicJaggedArray[jR - 1][c] = new Paper();

            int t1 = ArrayPerformance.Measure1D(oneD);
            int t2 = ArrayPerformance.MeasureRect2D(rect2D, nRows, nCols);
            int t3 = ArrayPerformance.MeasureJaggedEqual(jaggedEqual, nRows, nCols);
            int t4 = ArrayPerformance.MeasureDynamicJaggedArray(dynamicJaggedArray);

            Console.WriteLine();
            Console.WriteLine($"nRows = {nRows}, nColumns = {nCols}, nAll = {nAll}");
            Console.WriteLine("Час (мс) для операції: paper.Title = paper.Title + \"!\"");
            Console.WriteLine($"1D Paper[]: {t1} ms");
            Console.WriteLine($"2D Paper[,]: {t2} ms");
            Console.WriteLine($"2D JaggedEqual Paper[][]: {t3} ms");
            Console.WriteLine($"2D JaggedDynamic Paper[][]: {t4} ms");
        }
    }
}