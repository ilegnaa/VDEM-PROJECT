using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    public class FirebaseNotificationService
    {
        public FirebaseNotificationService()
        {
            // Initialize the Firebase App with credentials
            if (FirebaseApp.DefaultInstance == null)
            {
            FirebaseApp.Create(new AppOptions()
            {
                Credential = GoogleCredential.FromFile("private_key.json")
               
            });
            
            }
        }

    public async Task SendNotificationToMultipleDevices(List<string> deviceTokens, string title, string body)
    {
        const int batchSize = 500; // FCM limit for multicast
        var tokenBatches = deviceTokens.Select((token, index) => new { token, index })
                                       .GroupBy(x => x.index / batchSize)
                                       .Select(g => g.Select(x => x.token).ToList())
                                       .ToList();

        foreach (var batch in tokenBatches)
        {
            var message = new MulticastMessage()
            {
                Tokens = batch,
                Notification = new Notification()
                {
                    Title = title,
                    Body = body
                }
            };

            var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

            Console.WriteLine($"{response.SuccessCount} messages sent successfully.");
            if (response.FailureCount > 0)
            {
                for (int i = 0; i < response.Responses.Count; i++)
                {
                    if (!response.Responses[i].IsSuccess)
                    {
                        Console.WriteLine($"Failed to send to {batch[i]}: {response.Responses[i].Exception.Message}");
                    }
                }
            }
        }
    }

}






