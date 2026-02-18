using Myrsik.Data.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Myrsik.Services
{
    public class ViberService: IViberService
    {
        public const string VIBER_API = "https://chatapi.viber.com/pa/send_message";
        //public const string VIBER_TOKEN = "51daff484e27dfeb-89b4c4da22ebaf63-50767c5da65f1de0";
        public const string VIBER_TOKEN = "51dafa928ce7e7fd-11741306f4678974-c38a7b28385e5f6b";
        public const string AUTH_HEADER = "X-Viber-Auth-Token";
        //public const string USER_ID = "FyiGOVzY4zL+gyiOh+T83A=="; 
        public const string USER_ID = "o98I1lQFQQMvUzzB4bJpGg==";

        private readonly ILogService _logger;

        public ViberService(ILogService logger)
        {
            _logger = logger;
        }

        public async void SendMessage(string message)
        {
            try
            {
                using (var webClient = new HttpClient())
                {
                    webClient.DefaultRequestHeaders.Add(AUTH_HEADER, VIBER_TOKEN);

                    var data = new SendMessageRequest
                    {
                        Receiver = USER_ID,
                        Sender = new SendMessageSender { Name = "Myrzik.by"},
                        Message = message
                    };
                    var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
                    var httpResponse = await webClient.PostAsync(VIBER_API, content);
                    string json = await httpResponse.Content.ReadAsStringAsync();
                    var response = JsonConvert.DeserializeObject<SendMessageResponse>(json);
                    if (response == null)
                    {
                        _logger.Info("Failed to send viber message. Response is null");
                    }
                    else if (response.Status != 0)
                    {
                        _logger.Info(String.Format("Failed to send viber message: {1}. Response: {0}", json, response.StatusMessage));
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.Info("Failed to send viber message.");
                _logger.Error(ex, ex.Message);
            }
        }

        public class SendMessageRequest
        {
            [JsonProperty("receiver")]
            public string Receiver { get; set; }

            [JsonProperty("sender")]
            public SendMessageSender Sender { get; set; }

            [JsonProperty("type")]
            public string Type { get; set; } = "text";

            [JsonProperty("text")]
            public string Message { get; set; }
        }

        public class SendMessageSender
        {
            [JsonProperty("name")]
            public string Name { get; set; }
        }

        public class SendMessageResponse
        {
            [JsonProperty("status")]
            public int Status { get; set; }

            [JsonProperty("status_message")]
            public string StatusMessage { get; set; }

            [JsonProperty("message_token")]
            public string MessageToken { get; set; }
        }
    }
}
