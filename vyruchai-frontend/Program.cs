using Telegram.Bot;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    private static Status status;
    private static VyruchaiApiHandler vyruchaiApiHandler;
    static async Task Main()
    {
        status = Status.Empty;
        var bot = new TelegramBotClient("8541444252:AAHJ8ftdK8ObCCRr2HdxPCPJcl_n6Yvkzzw");
        vyruchaiApiHandler = new VyruchaiApiHandler("http://localhost:5000/");

        bot.StartReceiving(HandleUpdateAsync, HandleErrorAsync);

        Console.ReadLine(); // чтобы программа не закрылась
    }

    static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        var message = update.Message;
        if (message == null) return;
        var text = message.Text;
        if (text == "Cancel")
        {
            status = Status.Empty;
        }

        switch (status)
        {
            case Status.Empty:
                {
                    EmptyStatusHandler(bot, message, text);
                    break;
                }
            case Status.InShowRequestStatus:
                {
                    ShowRequestStatusHandler(bot, message, text);
                    break;
                }
            case Status.InCompleteRequest:
                {
                    CompleteRequestHandler(bot, message, text); 
                    break;
                }
            case Status.InCreateRequest:
                {
                    CreateRequestHandler(bot, message, text);
                    break;
                }
        }
    }
    static async void EmptyStatusHandler(ITelegramBotClient bot, Message message, string text)
    {
        if (text == "/start")
        {
            await bot.SendMessage(message.Chat.Id, "Choose a response", replyMarkup: new string[][]
            {
                ["Create request"],
                ["Show request status"],
                ["Complete request"]
            });
        }
        if (text == "Create request")
        {
            await bot.SendMessage(message.Chat.Id, "Enter request type", replyMarkup: new string[][]
            {
                ["Delivery"],
                ["Tech repair"],
                ["Cleaning"]
            });
            status = Status.InCreateRequest;
        }
        if (text == "Show request status")
        {
            await bot.SendMessage(message.Chat.Id, "Enter request ID");
            status = Status.InShowRequestStatus;
        }
        if (text == "Complete request")
        {
            await bot.SendMessage(message.Chat.Id, "Enter request ID");
            status = Status.InCompleteRequest;
        }
    }

    static async void ShowRequestStatusHandler(ITelegramBotClient bot, Message message, string text)
    {

        if (Guid.TryParse(text, out Guid result))
        {
            string reponse = await vyruchaiApiHandler.GetRequestStatus(result);
            await bot.SendMessage(message.Chat.Id, reponse);
            status = Status.Empty;
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, "ID not accepted");
        }
    }

    static async void CreateRequestHandler(ITelegramBotClient bot, Message message,string text)
    {
        string formatedString;
        if (text == "Delivery")
        {
            formatedString = "delivery";
        }
        else if (text == "Tech repair")
        {
            formatedString = "techrepair";
        }
        else if (text == "Cleaning")
        {
            formatedString = "cleaning";
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, "Invalid input");
            return;
        }
        CreateRequestResponseDto responseDto = await vyruchaiApiHandler.CreateRequest(formatedString);
        await bot.SendMessage(message.Chat.Id, $"Request ID: {responseDto.Id}\nRequest master: {responseDto.Name}\nRequestStatus: {responseDto.Status}");
    }

    static async void CompleteRequestHandler(ITelegramBotClient bot, Message message, string text)
    {
        if (Guid.TryParse(text, out Guid result))
        {
            string reponse = await vyruchaiApiHandler.CompleteRequest(result);
            await bot.SendMessage(message.Chat.Id, reponse);
            status = Status.Empty;
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, "ID not accepted");
        }
    }
    static Task HandleErrorAsync(
        ITelegramBotClient bot,
        Exception exception,
        CancellationToken token)
    {
        Console.WriteLine(exception.Message);
        return Task.CompletedTask;
    }

}
