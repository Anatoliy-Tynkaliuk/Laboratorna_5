using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LabArraysTiming
{
    public class ResearchTeam : Team, IComparer<ResearchTeam>, IEnumerable
    {
        private string _researchTopic;
        private TimeFrame _researchDuration;
        private List<Person> _members = new();
        private List<Paper> _papers = new();

        public ResearchTeam(
            string researchTopic,
            string organizationName,
            int registrationNumber,
            TimeFrame researchDuration,
            List<Person>? members,
            List<Paper>? papers)
            : base(organizationName, registrationNumber)
        {
            ResearchTopic = researchTopic;
            ResearchDuration = researchDuration;
            Members = members ?? new List<Person>();
            Papers = papers ?? new List<Paper>();
        }

        public ResearchTeam(string researchTopic, string organizationName, int registrationNumber, TimeFrame researchDuration)
            : this(researchTopic, organizationName, registrationNumber, researchDuration, new List<Person>(), new List<Paper>())
        {
        }

        public ResearchTeam() : this("Data", "Data Science", 1001, TimeFrame.Year)
        {
        }

        public string ResearchTopic
        {
            get => _researchTopic;
            set => _researchTopic = value ?? "";
        }

        public TimeFrame ResearchDuration
        {
            get => _researchDuration;
            set => _researchDuration = value;
        }

        public List<Person> Members
        {
            get => _members ??= new List<Person>();
            set => _members = value ?? new List<Person>();
        }

        public List<Paper> Papers
        {
            get => _papers ??= new List<Paper>();
            set => _papers = value ?? new List<Paper>();
        }

        public int MembersCount => Members.Count;

        public int PapersCount => Papers.Count;

        public Paper? LatestPaper
        {
            get
            {
                if (Papers == null || Papers.Count == 0)
                    return null;

                Paper latest = Papers[0];

                foreach (Paper paper in Papers)
                {
                    if (paper.PublishDate > latest.PublishDate)
                        latest = paper;
                }

                return latest;
            }
        }

        public Team Team
        {
            get => new Team(Name, RegistrationNumber);
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));

                Name = value.Name;
                RegistrationNumber = value.RegistrationNumber;
            }
        }

        public bool this[TimeFrame tf] => ResearchDuration == tf;

        public void AddPapers(params Paper[] newPapers)
        {
            if (newPapers == null || newPapers.Length == 0)
                return;

            foreach (Paper paper in newPapers)
            {
                if (paper != null)
                    Papers.Add(paper);
            }
        }

        public void AddMembers(params Person[] newMembers)
        {
            if (newMembers == null || newMembers.Length == 0)
                return;

            foreach (Person person in newMembers)
            {
                if (person != null)
                    Members.Add(person);
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"ResearchTopic: {ResearchTopic}");
            sb.AppendLine($"Organization: {Name}");
            sb.AppendLine($"RegistrationNumber: {RegistrationNumber}");
            sb.AppendLine($"Duration: {ResearchDuration}");

            sb.AppendLine("Members:");
            if (Members.Count > 0)
            {
                foreach (Person person in Members)
                    sb.AppendLine(person.ToString());
            }
            else
            {
                sb.AppendLine("(none)");
            }

            sb.AppendLine("Papers:");
            if (Papers.Count > 0)
            {
                foreach (Paper paper in Papers)
                    sb.AppendLine(paper.ToString());
            }
            else
            {
                sb.AppendLine("(none)");
            }

            return sb.ToString();
        }

        public override string ToShortString()
        {
            return $"ResearchTopic: {ResearchTopic}, Organization: {Name}, RegistrationNumber: {RegistrationNumber}, Duration: {ResearchDuration}, MembersCount: {MembersCount}, PapersCount: {PapersCount}";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;

            if (obj is not ResearchTeam other)
                return false;

            if (!base.Equals(obj) ||
                ResearchTopic != other.ResearchTopic ||
                ResearchDuration != other.ResearchDuration)
                return false;

            if (Members.Count != other.Members.Count || Papers.Count != other.Papers.Count)
                return false;

            for (int i = 0; i < Members.Count; i++)
            {
                if (!Members[i].Equals(other.Members[i]))
                    return false;
            }

            for (int i = 0; i < Papers.Count; i++)
            {
                if (!Papers[i].Equals(other.Papers[i]))
                    return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            int hash = HashCode.Combine(base.GetHashCode(), ResearchTopic, ResearchDuration);

            foreach (Person person in Members)
                hash = HashCode.Combine(hash, person);

            foreach (Paper paper in Papers)
                hash = HashCode.Combine(hash, paper);

            return hash;
        }

        public override object DeepCopy()
        {
            List<Person> membersCopy = new List<Person>();
            foreach (Person member in Members)
                membersCopy.Add((Person)member.DeepCopy());

            List<Paper> papersCopy = new List<Paper>();
            foreach (Paper paper in Papers)
                papersCopy.Add((Paper)paper.DeepCopy());

            return new ResearchTeam(ResearchTopic, Name, RegistrationNumber, ResearchDuration, membersCopy, papersCopy);
        }

        public IEnumerator GetEnumerator()
        {
            return new ResearchTeamEnumerator(this);
        }

        public IEnumerable<Person> GetMembersWithoutPublications()
        {
            foreach (Person member in Members)
            {
                bool hasPublication = false;

                foreach (Paper paper in Papers)
                {
                    if (paper.Author.Equals(member))
                    {
                        hasPublication = true;
                        break;
                    }
                }

                if (!hasPublication)
                    yield return member;
            }
        }

        public IEnumerable<Paper> GetRecentPublications(int years)
        {
            DateTime limitDate = DateTime.Now.AddYears(-years);

            foreach (Paper paper in Papers)
            {
                if (paper.PublishDate >= limitDate)
                    yield return paper;
            }
        }

        public IEnumerable<Person> GetMembersWithMultiplePublications()
        {
            foreach (Person member in Members)
            {
                int count = 0;

                foreach (Paper paper in Papers)
                {
                    if (paper.Author.Equals(member))
                        count++;
                }

                if (count > 1)
                    yield return member;
            }
        }

        public IEnumerable<Paper> GetPublicationsLastYear()
        {
            DateTime limitDate = DateTime.Now.AddYears(-1);

            foreach (Paper paper in Papers)
            {
                if (paper.PublishDate >= limitDate)
                    yield return paper;
            }
        }

        public int Compare(ResearchTeam? x, ResearchTeam? y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x is null)
                return -1;

            if (y is null)
                return 1;

            return string.Compare(x.ResearchTopic, y.ResearchTopic, StringComparison.OrdinalIgnoreCase);
        }
    }
}
