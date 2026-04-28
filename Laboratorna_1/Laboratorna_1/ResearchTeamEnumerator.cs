using System.Collections;
using System.Collections.Generic;

namespace LabArraysTiming
{
    public class ResearchTeamEnumerator : IEnumerator
    {
        private readonly List<Person> _list;
        private int _position = -1;

        public ResearchTeamEnumerator(ResearchTeam researchTeam)
        {
            _list = new List<Person>();

            foreach (Person member in researchTeam.Members)
            {
                bool hasPublication = false;

                foreach (Paper paper in researchTeam.Papers)
                {
                    if (paper.Author.Equals(member))
                    {
                        hasPublication = true;
                        break;
                    }
                }

                if (hasPublication)
                    _list.Add(member);
            }
        }

        public object Current => _list[_position];

        public bool MoveNext()
        {
            _position++;
            return _position < _list.Count;
        }

        public void Reset()
        {
            _position = -1;
        }
    }
}