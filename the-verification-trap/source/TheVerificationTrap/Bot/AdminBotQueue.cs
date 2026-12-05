using System.Threading.Channels;

namespace TheVerificationTrap.Bot;

public class AdminBotQueue
{
    private readonly Channel<int> channel = Channel.CreateUnbounded<int>();

    public void Enqueue(int reportId) => channel.Writer.TryWrite(reportId);

    public ChannelReader<int> Reader => channel.Reader;
}
