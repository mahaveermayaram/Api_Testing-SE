using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Delete_Api
    {
        // Payload validation 
        [Test]
        public async Task APITest_deleteResponse()
        {
            var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var page = await browser.NewPageAsync();

            //API URL

            string API_URL = "http://localhost:3000/players/26";

            // Validate the Get response
            //patch updates one field
            var response = await page.APIRequest.DeleteAsync(API_URL);
            // Reponse validation with status code
            Assert.That(response.Status, Is.EqualTo(200));
            var responseBody = await page.APIRequest.GetAsync(API_URL);
            Assert.That(responseBody.Status, Is.EqualTo(404));
            await page.CloseAsync();
        }
    }
}
