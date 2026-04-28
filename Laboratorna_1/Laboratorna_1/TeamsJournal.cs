using System.Collections.Generic;
using System.Text;

namespace LabArraysTiming
{
    public class TeamsJournal
    {
        private readonly List<TeamsJournalEntry> _entries = new();

        public void ResearchTeamChanged(object source, TeamListHandlerEventArgs args)
        {
            TeamsJournalEntry entry = new TeamsJournalEntry(
                args.CollectionName,
                args.ChangeType,
                args.ElementIndex
            );

            _entries.Add(entry);
        }

        public override string ToString()
        {
            if (_entries.Count == 0)
                return "Журнал порожній.";

            StringBuilder sb = new StringBuilder();

            foreach (TeamsJournalEntry entry in _entries)
            {
                sb.AppendLine(entry.ToString());
            }

            return sb.ToString();
        }
    }
}