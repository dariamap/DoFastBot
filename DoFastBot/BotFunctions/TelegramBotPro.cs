using Npgsql;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace DoFastBot.BotFunctions
{
    public class TelegramBotPro:TelegramBotClient
    {

        public TelegramBotPro(string token):base(token)
        {

        }
         public async Task<Message> SendTextMessageAsync(ChatId chatId,string text, int? messageThreadId=null,Telegram.Bot.Types.Enums.ParseMode? parseMode=null,System.Collections.Generic.IEnumerable<MessageEntity> entities=null,
                                                    bool? disableWebPagePreview = null, bool? disableNotification = null, bool? protectContent=null, int? replyToMessageId=null, bool? allowSendingWithoutReply= null, IReplyMarkup replyMarkup=null,
                                                    System.Threading.CancellationToken cancellationToken = default)
        {

            return await TelegramBotClientExtensions.SendTextMessageAsync(this, chatId, text, messageThreadId, parseMode, entities,
                                                    disableWebPagePreview, disableNotification, protectContent, replyToMessageId, allowSendingWithoutReply, replyMarkup,
                                                     cancellationToken);
        }

    }
}
