using Telegram.Bot;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    private static Status status;
    private static VyruchaiApiHandler vyruchaiApiHandler;
    private static List<string> Fields = new List<string>();
    static async Task Main()
    {
        status = Status.Empty;
        var bot = new TelegramBotClient("8541444252:AAHJ8ftdK8ObCCRr2HdxPCPJcl_n6Yvkzzw");
        vyruchaiApiHandler = new VyruchaiApiHandler("http://localhost:5047/");

        bot.StartReceiving(HandleUpdateAsync, HandleErrorAsync);

        Console.ReadLine();
    }

    static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        var message = update.Message;
        if (message == null) return;
        var text = message.Text;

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
            case Status.InDelivery:
                {
                    await CreateDelivery(bot, message, text);
                    break;
                }
            case Status.InCleaning:
                {
                    await CreateCleaning(bot, message, text);
                    break;
                }
            case Status.InTechRepair:
                {
                    CreateTechRepair(bot, message, text);
                    break;
                }
            case Status.InTechRepairUrgency:
                {
                    await CreateTechRepairUrgency(bot, message, text);
                    break;
                }

        }
        if (status == Status.AfterCreatingRequest)
        {
            ChooseResponse(bot, message);
            status = Status.Empty;
        }
    }

    static async void EmptyStatusHandler(ITelegramBotClient bot, Message message, string text)
    {
        if (text == "/start")
        {
            ChooseResponse(bot, message);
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
    static async void ChooseResponse(ITelegramBotClient bot, Message message)
    {
        await bot.SendMessage(message.Chat.Id, "Choose a response", replyMarkup: new string[][]
        {
            ["Create request"],
            ["Show request status"],
            ["Complete request"]
        });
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

    static async void CreateRequestHandler(ITelegramBotClient bot, Message message, string text)
    {
        if (text == "Delivery")
        {
            await bot.SendMessage(message.Chat.Id, "Enter the order amount");
            status = Status.InDelivery;
        }
        else if (text == "Tech repair")
        {
            await bot.SendMessage(message.Chat.Id, "Describe your technical problem");
            status = Status.InTechRepair;
        }
        else if (text == "Cleaning")
        {
            await bot.SendMessage(message.Chat.Id, "Enter the area of ​​the apartment");
            status = Status.InCleaning;
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, "Invalid input");
            return;
        }
    }

    static async Task PrintInfo(ITelegramBotClient bot, Message message, string requestType)
    {
        CreateRequestResponseDto responseDto = await vyruchaiApiHandler.CreateRequest(requestType, Fields);
        if (responseDto.Sum != 0)
        {
            await bot.SendMessage(message.Chat.Id, $"Request ID: {responseDto.Id}\nRequest master: {responseDto.Name}\nRequest status: {responseDto.Status}\nPrice: {responseDto.Sum}");
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, $"Request ID: {responseDto.Id}\nRequest master: {responseDto.Name}\nRequest status: {responseDto.Status}");
        }
        Fields.Clear();
        status = Status.AfterCreatingRequest;
    }

    static async Task CreateDelivery(ITelegramBotClient bot, Message message, string text)
    {
        Fields.Add(text);
        await PrintInfo(bot, message, "delivery");
    }

    static async Task CreateCleaning(ITelegramBotClient bot, Message message, string text)
    {
        Fields.Add(text);
        await PrintInfo(bot, message, "cleaning");
    }

    static async void CreateTechRepair(ITelegramBotClient bot, Message message, string text)
    {
        Fields.Add(text);
        await bot.SendMessage(message.Chat.Id, "Choose urgency", replyMarkup: new string[][]
        {
            ["In one hour"],
            ["In one week"],
            ["When ready"]
        });
        status = Status.InTechRepairUrgency;
    }

    static async Task CreateTechRepairUrgency(ITelegramBotClient bot, Message message, string text)
    {
        string urgency;
        if (text == "In one hour")
            urgency = "InOneHour";
        else if (text == "In one week")
            urgency = "InOneWeek";
        else if (text == "When ready")
            urgency = "WhenReady";
        else
        {
            await bot.SendMessage(message.Chat.Id, "Invalid input. Choose one of the options.");
            return;
        }
        Fields.Add(urgency);
        await PrintInfo(bot, message, "techrepair");
    }

    static async void CompleteRequestHandler(ITelegramBotClient bot, Message message, string text)
    {
        if (Guid.TryParse(text, out Guid result))
        {
            string response = await vyruchaiApiHandler.CompleteRequest(result);
            await bot.SendMessage(message.Chat.Id, response);
            status = Status.Empty;
        }
        else
        {
            await bot.SendMessage(message.Chat.Id, "ID not accepted");
        }
    }
    static Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken token)
    {
        Console.WriteLine(exception.Message);
        return Task.CompletedTask;
    }
}