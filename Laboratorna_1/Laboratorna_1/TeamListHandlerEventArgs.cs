using System;

namespace LabArraysTiming
{
    public class TeamListHandlerEventArgs : EventArgs
    {
        public string CollectionName { get; set; }
        public string ChangeType { get; set; }
        public int ElementIndex { get; set; }

        public TeamListHandlerEventArgs()
        {
            CollectionName = "";
            ChangeType = "";
            ElementIndex = -1;
        }

        public TeamListHandlerEventArgs(string collectionName, string changeType, int elementIndex)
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