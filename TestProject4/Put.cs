using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Put_Api
    {
        // Payload validation 
        [Test]
        public async Task APITest_putResponse()
        {
            var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var page = await browser.NewPageAsync();

            //API URL

            string API_URL = "http://localhost:3000/players/1";
            // Validate the Get response
            //patch updates one field
            var response = await page.APIRequest.PutAsync(API_URL, new APIRequestContextOptions
            {
                DataObject = new
                {
                    id = 1,
                    name = "This the football guy",
                    sport = "football"
                }
            }
            );
            // Reponse validation with status code
            Assert.That(response.Status, Is.EqualTo(200));
            string reponseBody = await response.TextAsync();
            Assert.That(reponseBody, Does.Contain("This the football guy"));
            await page.CloseAsync();
        }
    }
}
