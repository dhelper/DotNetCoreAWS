using Amazon.SQS;
using Amazon.SQS.Model;

namespace QueueListener;

class QueueWrapper
{
    private readonly IAmazonSQS _sqs;

    public QueueWrapper(IAmazonSQS sqs)
    {
        _sqs = sqs;
    }

    public async Task<string> GetQueueUrl(string queueName)
    {
        Console.WriteLine("Check if queue exist");

        var queueUrl = await CheckIfQueueExist(queueName);

        if (queueUrl == null)
        {
            Console.WriteLine("Creating new Queue");
            queueUrl = await CreateNewQueue(queueName);
        }

        return queueUrl;
    }

    public async Task<string> GetNextMessage(string queueUrl, CancellationToken cancellationToken = default)
    {
        var receiveMessageRequest = new ReceiveMessageRequest
        {
            QueueUrl = queueUrl,
            MaxNumberOfMessages = 1
        };

        var result = string.Empty;
        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            var response = await _sqs.ReceiveMessageAsync(receiveMessageRequest, cancellationToken);
            if (response.Messages == null || response.Messages.Count == 0)
                continue;

            var message = response.Messages[0];
            result = message.Body;

            var deleteRequest = new DeleteMessageRequest
            {
                QueueUrl = queueUrl,
                ReceiptHandle = message.ReceiptHandle
            };
            await _sqs.DeleteMessageAsync(deleteRequest, cancellationToken);
        } while (result == string.Empty);

        return result;
    }

    private async Task<string?> CheckIfQueueExist(string queueName)
    {
        var listQueuesRequest = new ListQueuesRequest
        {
            QueueNamePrefix = queueName
        };

        var listQueuesResponse = await _sqs.ListQueuesAsync(listQueuesRequest);

        var queueUrl = listQueuesResponse.QueueUrls.FirstOrDefault(s => s.Contains(queueName));
        return queueUrl;
    }

    private async Task<string> CreateNewQueue(string queueName)
    {
        var sqsRequest = new CreateQueueRequest
        {
            QueueName = queueName,
            Attributes = new Dictionary<string, string>
            {
                { "ReceiveMessageWaitTimeSeconds", "20" }
            }
        };
        var createQueueResponse = await _sqs.CreateQueueAsync(sqsRequest);
        return createQueueResponse.QueueUrl;
    }
}
