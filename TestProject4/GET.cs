using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Get_Api
    {
        //playload validation of api
        [Test]
        public async Task APITest_GetResponse()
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
            var response = await page.APIRequest.GetAsync(API_URL);
            // Reponse validation with status code
            Assert.That(response.Status, Is.EqualTo(200));
            string reponseBody = await response.TextAsync();
            Assert.That(reponseBody, Does.Contain("Kohli"));
            await page.CloseAsync();
        }
    }
}
