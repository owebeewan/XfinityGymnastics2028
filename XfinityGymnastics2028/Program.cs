using Common;
using System.Text.RegularExpressions;

var pageUrl = "https://xfinitychampionships.com/info/";

using var client = new HttpClient();
var html = await client.GetStringAsync(pageUrl);

var count2028 = Regex.Count(html, "2028");

var found =
 count2028 > 1 &&
 html.Contains("Xfinity", StringComparison.OrdinalIgnoreCase);

if (found)
{
    var options = Options.GetOptions();
    await GraphMailer.SendEmailNotificationAsync(options.Email, "Xfinity Gymnastics 2028 Found", $"The page {pageUrl} contains the keywords '2028' and 'Xfinity'.");
}
else if (DateTime.Now.Month > 5)
{
    var options = Options.GetOptions();
    await GraphMailer.SendEmailNotificationAsync(options.Email, "Xfinity Gymnastics 2028 Not Found", $"The page {pageUrl} does not contain the keywords '2028' and 'Xfinity'.");
}