public class Reader
{
    private static int NextId = 1;

    public string ReaderName { get; private set; }
    public int ReaderAge { get; private set; }
    public int ReaderId { get; private set; }

    public Reader(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Invalid name.", nameof(name));
        }
        if (age < 1 || age > 120)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Invalid age.");
        }

        this.ReaderName = name;
        this.ReaderAge = age;
        this.ReaderId = NextId++;
    }
}