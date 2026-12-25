using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Post_Api
    {
        // Payload validation 
        [Test]
        public async Task APITest_postResponse()
        {
            var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var page = await browser.NewPageAsync();

            //API URL

            string API_URL = "http://localhost:3000/players";

            // Validate the Get response
            var response = await page.APIRequest.PostAsync(API_URL, new APIRequestContextOptions
            {
                DataObject = new
                {
                    id = 26,
                    name = "sanju samson",
                    sport = "cricket"
                }
            }
            );
            // Reponse validation with status code
            Assert.That(response.Status, Is.EqualTo(201));
            string reponseBody = await response.TextAsync();
            Assert.That(reponseBody, Does.Contain("sanju samson"));
            await page.CloseAsync();
        }
    }
}
