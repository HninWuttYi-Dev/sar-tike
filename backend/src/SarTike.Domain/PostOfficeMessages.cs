namespace SarTike.Domain;

/// <summary>
/// Centralised Burmese message templates for validation, errors, and post-office audit logs.
/// WHY: Keeping all user-facing strings in one static class prevents inline magic strings
/// in services and handlers, making wording consistent and easy to review.
/// </summary>
public static class PostOfficeMessages
{
    public const string EmptyTitle = "စာခေါင်းစဉ် ထည့်ပေးပါ။";
    public const string EmptyBody = "စာကိုယ် ထည့်ပေးပါ။";
    public const string SameSenderAndReceiver = "စာရေးသူနဲ့ လက်ခံသူ မတူအောင် ရွေးပေးပါ။";
    public const string SenderNotFound = "စာရေးသူကို ရှာမတွေ့ပါ။";
    public const string ReceiverNotFound = "လက်ခံသူကို ရှာမတွေ့ပါ။";
    public const string UnexpectedSendError = "စာပို့ရာတွင် အမှားတစ်ခု ဖြစ်ပွားခဲ့ပါသည်။ ထပ်မံကြိုးစားကြည့်ပါ။";
    public const string LetterNotFound = "စာကို ရှာမတွေ့ပါ။";
    public const string PersonNotFound = "လူကို ရှာမတွေ့ပါ။";

    public static string LetterSent(string senderName, string receiverName, string title) =>
        $"{senderName} က {receiverName} ဆီ '{title}' စာကို စာတိုက်မှာ အပ်လိုက်တယ်";

    public static string LetterDelivered(string receiverName, string title) =>
        $"စာတိုက်က {receiverName} ရဲ့ စာတိုက်ပုံးထဲ '{title}' စာကို ပို့ပေးလိုက်ပြီ";

    public static string LetterNotified(string receiverName, string title) =>
        $"{receiverName} ဆီ '{title}' စာရောက်ကြောင်း အကြောင်းကြားလိုက်တယ်";

    public static string LetterRejected(string reason) =>
        $"စာပို့တာကို ပယ်ချလိုက်တယ် — {reason}";
}
