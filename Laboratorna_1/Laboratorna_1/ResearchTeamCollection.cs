using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LabArraysTiming
{
    public class ResearchTeamCollection
    {
        private readonly List<ResearchTeam> _researchTeams = new();

        public string CollectionName { get; set; }

        public event TeamListHandler? ResearchTeamAdded;
        public event TeamListHandler? ResearchTeamInserted;

        public ResearchTeamCollection()
        {
            CollectionName = "";
        }

        public ResearchTeamCollection(string collectionName)
        {
            CollectionName = collectionName;
        }

        public ResearchTeam this[int index]
        {
            get => _researchTeams[index];
            init
            {
                if (index >= 0 && index < _researchTeams.Count)
                    _researchTeams[index] = value;
            }
        }

        public void AddDefaults()
        {
            ResearchTeam rt1 = new ResearchTeam("Machine Learning", "CHNU", 101, TimeFrame.Year);
            rt1.AddMembers(
                new Person("Анатолій", "Тинкалюк", new System.DateTime(2006, 5, 10)),
                new Person("Ігор", "Глушко", new System.DateTime(1999, 8, 25))
            );
            rt1.AddPapers(
                new Paper("ML in Education", rt1.Members[0], new System.DateTime(2024, 5, 10)),
                new Paper("ML in Healthcare", rt1.Members[1], new System.DateTime(2025, 2, 11))
            );

            ResearchTeam rt2 = new ResearchTeam("Cybersecurity", "CHNU", 205, TimeFrame.TwoYears);
            rt2.AddMembers(
                new Person("Олег", "Михайлюк", new System.DateTime(1995, 11, 3)),
                new Person("Віктор", "Кубаш", new System.DateTime(2006, 3, 12)),
                new Person("Марія", "Іванюк", new System.DateTime(2001, 7, 20))
            );
            rt2.AddPapers(
                new Paper("Network Security", rt2.Members[0], new System.DateTime(2023, 10, 5))
            );

            ResearchTeam rt3 = new ResearchTeam("Data Mining", "CHNU", 150, TimeFrame.Long);
            rt3.AddMembers(
                new Person("Ірина", "Петренко", new System.DateTime(1998, 4, 14))
            );
            rt3.AddPapers(
                new Paper("Data Mining Basics", rt3.Members[0], new System.DateTime(2022, 9, 1)),
                new Paper("Advanced Data Mining", rt3.Members[0], new System.DateTime(2024, 1, 25)),
                new Paper("Big Data Analysis", rt3.Members[0], new System.DateTime(2025, 3, 19))
            );

            AddResearchTeams(rt1, rt2, rt3);
        }

        public void AddResearchTeams(params ResearchTeam[] researchTeams)
        {
            if (researchTeams == null)
                return;

            foreach (ResearchTeam team in researchTeams)
            {
                if (team != null)
                {
                    _researchTeams.Add(team);
                    OnResearchTeamAdded("Елемент додано в кінець колекції", _researchTeams.Count - 1);
                }
            }
        }

        public void InsertAt(int j, ResearchTeam researchTeam)
        {
            if (researchTeam == null)
                return;

            if (j >= 0 && j < _researchTeams.Count)
            {
                _researchTeams.Insert(j, researchTeam);
                OnResearchTeamInserted("Елемент вставлено в колекцію", j);
            }
            else
            {
                _researchTeams.Add(researchTeam);
                OnResearchTeamAdded("Елемент додано в кінець колекції, бо позиція відсутня", _researchTeams.Count - 1);
            }
        }

   

        protected virtual void OnResearchTeamAdded(string changeType, int index)
        {
            ResearchTeamAdded?.Invoke(this, new TeamListHandlerEventArgs(CollectionName, changeType, index));
        }

        protected virtual void OnResearchTeamInserted(string changeType, int index)
        {
            ResearchTeamInserted?.Invoke(this, new TeamListHandlerEventArgs(CollectionName, changeType, index));
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            if (_researchTeams.Count == 0)
                return "Колекція порожня.";

            foreach (ResearchTeam team in _researchTeams)
                sb.AppendLine(team.ToString());

            return sb.ToString();
        }

        public virtual string ToShortList()
        {
            StringBuilder sb = new StringBuilder();

            if (_researchTeams.Count == 0)
                return "Колекція порожня.";

            foreach (ResearchTeam team in _researchTeams)
                sb.AppendLine(team.ToShortString());

            return sb.ToString();
        }

        public void SortByRegistrationNumber()
        {
            _researchTeams.Sort();
        }

        public void SortByResearchTopic()
        {
            _researchTeams.Sort(new ResearchTeam());
        }

        public void SortByPublicationsCount()
        {
            _researchTeams.Sort(new ResearchTeamPublicationsComparer());
        }

        public int MinRegistrationNumber
        {
            get
            {
                if (_researchTeams.Count == 0)
                    return 0;

                return _researchTeams.Min(SelectRegistrationNumber);
            }
        }

        public IEnumerable<ResearchTeam> TwoYearsResearch
        {
            get => _researchTeams.Where(IsTwoYearsResearch);
        }

        public List<ResearchTeam> NGroup(int value)
        {
            return _researchTeams
                .GroupBy(SelectMembersCount)
                .Where(group => group.Key == value)
                .SelectMany(group => group)
                .ToList();
        }

        public IEnumerable<IGrouping<int, ResearchTeam>> GroupByPublicationsCount()
        {
            return _researchTeams.GroupBy(SelectPapersCount);
        }

        private static int SelectRegistrationNumber(ResearchTeam rt) => rt.RegistrationNumber;
        private static bool IsTwoYearsResearch(ResearchTeam rt) => rt.ResearchDuration == TimeFrame.TwoYears;
        private static int SelectMembersCount(ResearchTeam rt) => rt.MembersCount;
        private static int SelectPapersCount(ResearchTeam rt) => rt.PapersCount;
    }
}