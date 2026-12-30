using ObserverDP;

internal class Program
{
    // Shaaraf Ameen 25-ST-046
    private static void Main(string[] args)
    {
        YouTubeChannel channel = new YouTubeChannel();

        IObserver user1 = new Subscriber("Hamza");
        IObserver user2 = new Subscriber("Bilal");
        IObserver user3 = new Subscriber("Usman");

        // Subscribe users
        channel.Subscribe(user1);
        channel.Subscribe(user2);
        channel.Subscribe(user3);

        // Upload video
        channel.UploadVideo("Design Patterns in C#");
    }
}
