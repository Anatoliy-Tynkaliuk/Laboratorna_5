namespace LabArraysTiming
{
    public class TeamsJournalEntry
    {
        public string CollectionName { get; set; }
        public string ChangeType { get; set; }
        public int ElementIndex { get; set; }

        public TeamsJournalEntry(string collectionName, string changeType, int elementIndex)
        {
            CollectionName = collectionName;
            ChangeType = changeType;
            ElementIndex = elementIndex;
        }

        public override string ToString()
        {
            return $"CollectionName: {CollectionName}, ChangeType: {ChangeType}, ElementIndex: {ElementIndex}";
        }
    }
}