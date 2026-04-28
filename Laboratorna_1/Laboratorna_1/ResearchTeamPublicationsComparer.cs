using System.Collections.Generic;

namespace LabArraysTiming
{
    public class ResearchTeamPublicationsComparer : IComparer<ResearchTeam>
    {
        public int Compare(ResearchTeam? x, ResearchTeam? y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x is null)
                return -1;

            if (y is null)
                return 1;

            return x.PapersCount.CompareTo(y.PapersCount);
        }
    }
}