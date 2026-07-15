using XfinityTVEmulator.Models;

namespace XfinityTVEmulator.Services
{
    public class XfinityService
    {
        private HttpClient _httpClient;

        public XfinityService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Channel>> GetChannelsAsync()
        {
            // Mock data - Replace with actual Xfinity API calls
            var mockChannels = new List<Channel>
            {
                new Channel
                {
                    Number = 2,
                    Name = "HGTV",
                    CurrentProgram = "Home Renovation",
                    Description = "Transform your home",
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(1)
                },
                new Channel
                {
                    Number = 5,
                    Name = "HBO",
                    CurrentProgram = "Movie Special",
                    Description = "Premium entertainment",
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(2)
                },
                new Channel
                {
                    Number = 10,
                    Name = "ESPN",
                    CurrentProgram = "Sports Tonight",
                    Description = "Live sports action",
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(3)
                },
                new Channel
                {
                    Number = 15,
                    Name = "CNN",
                    CurrentProgram = "News Update",
                    Description = "Breaking news coverage",
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(1)
                },
                new Channel
                {
                    Number = 20,
                    Name = "Netflix",
                    CurrentProgram = "Original Series",
                    Description = "Streaming content",
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(1.5)
                }
            };

            return await Task.FromResult(mockChannels);
        }

        public async Task<Channel> GetChannelDetailsAsync(int channelNumber)
        {
            // Placeholder for actual API call
            await Task.Delay(100);
            return new Channel
            {
                Number = channelNumber,
                Name = $"Channel {channelNumber}",
                CurrentProgram = "Sample Program",
                Description = "Program description"
            };
        }
    }
}