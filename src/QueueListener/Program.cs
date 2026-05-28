using Amazon;
using Amazon.Runtime.CredentialManagement;
using Amazon.SQS;

namespace QueueListener;

class Program
{
    private const string QueueName = "MyMessageQ";

    public static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        IAmazonSQS sqs;

        if (args.Contains("--local"))
        {
            var config = new AmazonSQSConfig { ServiceURL = "http://127.0.0.1:4100" };
            sqs = new AmazonSQSClient(config);
        }
        else
        {
            var chain = new CredentialProfileStoreChain();
            var profileName = Environment.GetEnvironmentVariable("AWS_PROFILE") ?? "default";

            if (!chain.TryGetAWSCredentials(profileName, out var awsCredentials))
            {
                Console.WriteLine($"Can't find profile '{profileName}', configure profile and try again");
                return;
            }

            sqs = new AmazonSQSClient(awsCredentials, RegionEndpoint.EUCentral1);
        }

        var wrapper = new QueueWrapper(sqs);

        var queueUrl = await wrapper.GetQueueUrl(QueueName);
        Console.WriteLine($"Listening for messages, queue url: {queueUrl}");

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var message = await wrapper.GetNextMessage(queueUrl, cts.Token);
                Console.WriteLine(message);
                Console.WriteLine("-----------------");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Shutting down gracefully...");
        }
    }
}
