using CyberQuest.Models;

namespace CyberQuest.Services;

/// <summary>
/// All scenario content lives here. To add one, copy an entry and edit the text.
/// Later this can be swapped for a JSON file or Firebase without touching the page.
/// </summary>
public static class ScenarioLibrary
{
    private static readonly List<Scenario> All = new()
    {
        // ---------------- Phishing emails ----------------
        new()
        {
            Id = "ph-1", CategoryId = "phishing", Format = ScenarioFormat.Email,
            Sender = "security-alert@banK0fAmerica-verify.com",
            Subject = "Account suspended - act now",
            Body = "Dear Customer, your account has been suspended due to unusual activity. Click below within 24 hours to verify your identity or your account will be closed.",
            ActionLabel = "Verify my account now",
            IsScam = true,
            Explanation = "Real banks use their own verified web address and never threaten to close your account over email.",
            Clues = new[]
            {
                "The sender's address is misspelled and has extra words",
                "It creates panic with a 24-hour deadline",
                "It says \"Dear Customer\" instead of your name"
            }
        },
        new()
        {
            Id = "ph-2", CategoryId = "phishing", Format = ScenarioFormat.Email,
            Sender = "notices@yourlibrary.org",
            Subject = "Your library book is due Friday",
            Body = "Hello Margaret, this is a reminder that \"The Thursday Murder Club\" is due back on Friday. You can renew it by signing in on our website yourself, or by calling the front desk.",
            IsScam = false,
            Explanation = "This is a routine reminder. It asks for nothing and lets you decide how to respond.",
            Clues = new[]
            {
                "It uses your name",
                "There is no pressure and no payment request",
                "It tells you to visit the website yourself instead of clicking a link"
            }
        },
        new()
        {
            Id = "ph-3", CategoryId = "phishing", Format = ScenarioFormat.Email,
            Sender = "delivery@postal-redelivery.net",
            Subject = "Package on hold: pay $1.99 fee",
            Body = "We could not deliver your package. Pay a small redelivery fee within 12 hours or it will be returned to the sender.",
            ActionLabel = "Pay redelivery fee",
            IsScam = true,
            Explanation = "Delivery services do not ask for card details by email. Small fees are used to steal your payment information.",
            Clues = new[]
            {
                "The web address is not the real postal service",
                "A tiny fee and a short deadline are designed to make you act without thinking",
                "It never says what the package is or who sent it"
            }
        },

        // ---------------- Phone scams ----------------
        new()
        {
            Id = "pn-1", CategoryId = "phone", Format = ScenarioFormat.PhoneCall,
            Sender = "Unknown number (\"IRS Agent\")",
            Body = "This is Agent Miller from the IRS. You owe back taxes and a warrant will be issued today unless you pay with gift cards right now. Do not hang up and do not tell anyone.",
            IsScam = true,
            Explanation = "The IRS contacts people by mail first and never demands gift cards or threatens immediate arrest.",
            Clues = new[]
            {
                "Payment by gift card is a scammer's signature",
                "Threats of arrest are meant to scare you",
                "Being told to keep it secret stops you from checking with family"
            }
        },
        new()
        {
            Id = "pn-2", CategoryId = "phone", Format = ScenarioFormat.PhoneCall,
            Sender = "Riverside Pharmacy (saved contact)",
            Body = "Hello, this is Riverside Pharmacy. Your prescription is ready for pickup. You can stop by any time before 8 pm. No action is needed over the phone.",
            IsScam = false,
            Explanation = "This is a normal pickup reminder from a number you already know.",
            Clues = new[]
            {
                "It comes from a contact you saved yourself",
                "It does not ask for personal details or money",
                "There is no deadline or threat"
            }
        },

        // ---------------- Tech support scams ----------------
        new()
        {
            Id = "tc-1", CategoryId = "tech", Format = ScenarioFormat.PhoneCall,
            Sender = "Unknown number (\"Microsoft Support\")",
            Body = "We have detected a dangerous virus on your computer. I need you to turn it on and let me connect remotely so I can fix it before your files are lost.",
            IsScam = true,
            Explanation = "Companies like Microsoft do not call people about viruses. Remote access lets scammers steal from you.",
            Clues = new[]
            {
                "Real tech companies do not cold-call you",
                "They ask for remote access to your computer",
                "They use fear of losing your files"
            }
        },
        new()
        {
            Id = "tc-2", CategoryId = "tech", Format = ScenarioFormat.Email,
            Sender = "billing@antivirus-renew-support.com",
            Subject = "Your subscription has renewed: $349.99",
            Body = "Your antivirus subscription has renewed for $349.99. If you did not authorize this, call 1-800-555-0142 immediately for a refund.",
            ActionLabel = "Call now to cancel",
            IsScam = true,
            Explanation = "This trick gets you to call the scammer, who then asks for your bank details to \"refund\" you.",
            Clues = new[]
            {
                "A large surprise charge is meant to alarm you",
                "It pushes you to call a number in the email",
                "The sender's web address does not match a real company"
            }
        },

        // ---------------- Romance and lottery scams ----------------
        new()
        {
            Id = "rm-1", CategoryId = "romance", Format = ScenarioFormat.TextMessage,
            Sender = "Daniel (new online friend)",
            Body = "Hi beautiful, I'm stuck overseas on the oil rig and my account is frozen. Could you buy two $200 gift cards for me? I'll pay you back, I love you.",
            IsScam = true,
            Explanation = "Someone you have never met in person asking for gift cards or money is a classic romance scam.",
            Clues = new[]
            {
                "You have never met this person face to face",
                "There is an emergency that only money can fix",
                "Gift cards cannot be traced or recovered"
            }
        },
        new()
        {
            Id = "rm-2", CategoryId = "romance", Format = ScenarioFormat.Email,
            Sender = "claims@intl-email-lottery.org",
            Subject = "CONGRATULATIONS! You won $2,500,000",
            Body = "You have been selected as the winner of the International Email Lottery. To release your prize, send a $250 processing fee today.",
            ActionLabel = "Claim my prize",
            IsScam = true,
            Explanation = "You cannot win a lottery you never entered, and real prizes never require you to pay first.",
            Clues = new[]
            {
                "You did not enter any lottery",
                "You are asked to pay money to receive money",
                "The excited, urgent tone is meant to rush you"
            }
        },
        new()
        {
            Id = "rm-3", CategoryId = "romance", Format = ScenarioFormat.TextMessage,
            Sender = "Emma (saved contact)",
            Body = "Hi Grandma! Are we still on for Sunday dinner? I'll bring dessert.",
            IsScam = false,
            Explanation = "This is a normal message from a saved contact. It asks for no money and no personal information.",
            Clues = new[]
            {
                "It comes from a contact you saved",
                "It mentions a real shared plan",
                "Nothing is being asked of you urgently"
            }
        },
    };

    public static List<Scenario> ForCategory(string categoryId) =>
        All.Where(s => s.CategoryId == categoryId).ToList();
}
