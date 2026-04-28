namespace LabArraysTiming
{
    public interface INameAndCopy
    {
        string Name { get; set; }
        object DeepCopy();
    }
}