using System;

namespace CyberSecurityAwarnessBot.Services
{
    public class ResponseService
    {
        public string GetResponse(string input)
        {
            input = input.ToLower();

            if (input.Contains("hello") || input.Contains("hi"))
                return "Hello! How can I help you stay secure today?";

            if (input.Contains("password"))
                return "Use strong passwords with uppercase, numbers, and symbols. Consider a password manager!";

            if (input.Contains("phishing"))
                return "Phishing is a scam where attackers trick you into giving personal info. Always check the sender's email address!";

            if (input.Contains("purpose"))
                return "My purpose is to educate you on basic cybersecurity hygiene!";

            return "I’m not sure how to respond to that. Try asking about 'passwords' or 'phishing'.";
        }
    }
}