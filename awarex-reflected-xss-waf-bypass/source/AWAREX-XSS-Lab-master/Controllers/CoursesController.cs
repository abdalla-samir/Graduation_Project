
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using AWAREX_XSS_Lab.Models;
using AWAREX_XSS_Lab.Services;

namespace AWAREX_XSS_Lab.Controllers
{
    [ApiController]
    [Route("courses")]
    public class CoursesController : ControllerBase
    {
        private readonly SimpleWaf _waf;

        private static readonly Regex EventAttribute = new(
            @"\bon[a-z]+\s*=",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly List<Course> Courses = new()
        {
            new Course
            {
                Id = 1,
                Code = "BME301",
                Name = "Biomedical Engineering",
                CreditHours = 3
            },
            new Course
            {
                Id = 2,
                Code = "CS201",
                Name = "Programming Fundamentals",
                CreditHours = 3
            },
            new Course
            {
                Id = 3,
                Code = "EE202",
                Name = "Digital Electronics",
                CreditHours = 2
            }
        };

        public CoursesController(SimpleWaf waf)
        {
            _waf = waf;
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string q = "")
        {
            if (_waf.IsBlocked(q))
            {
                return BadRequest("Request blocked by WAF");
            }

            if (EventAttribute.IsMatch(q))
            {
                Response.Cookies.Append(
                    "lab_bypass",
                    "1",
                    new CookieOptions
                    {
                        HttpOnly = true,
                        SameSite = SameSiteMode.Lax,
                        Secure = Request.IsHttps,
                        Path = "/"
                    });
            }

            var results = Courses
                .Where(c =>
                    c.Name.Contains(
                        q,
                        StringComparison.OrdinalIgnoreCase) ||
                    c.Code.Contains(
                        q,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            string courseRows = string.Join(
                "",
                results.Select(c => $@"
                    <tr class='border-b border-border'>
                        <td class='py-3 pr-6 font-medium text-primary'>{HtmlEncoder.Default.Encode(c.Code)}</td>
                        <td class='py-3 pr-6'>{HtmlEncoder.Default.Encode(c.Name)}</td>
                        <td class='py-3'>{c.CreditHours}</td>
                    </tr>
                ")
            );

            string resultsBlock = results.Count == 0
                ? "<p class='bg-white rounded p-4'>No courses matched your search.</p>"
                : $@"
                    <div class='bg-white rounded p-4 shadow-sm overflow-auto'>
                        <table class='w-full text-sm'>
                            <thead>
                                <tr class='text-left text-text-secondary border-b border-border'>
                                    <th class='py-2 pr-6'>Code</th>
                                    <th class='py-2 pr-6'>Course</th>
                                    <th class='py-2'>Credit Hours</th>
                                </tr>
                            </thead>
                            <tbody>{courseRows}</tbody>
                        </table>
                    </div>";

            string html = $@"
                <!doctype html>
                <html lang='en' class='h-full antialiased'>
                <head>
                    <meta charset='utf-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1'>
                    <base href='/'>
                    <title>Course Search · AWAREX University</title>
                    <link rel='stylesheet' href='./src/output.css'>
                </head>
                <body class='min-h-full flex flex-col bg-background'>
                    <header class='bg-surface p-4 flex items-center justify-between gap-4'>
                        <a href='./index.html' class='flex items-center gap-2 text-white'>
                            <svg class='w-8 h-8' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'><path d='M12 2 4 5v6c0 5 3.4 9.4 8 11 4.6-1.6 8-6 8-11V5z'/><path d='m8.5 11.5 3.5-2 3.5 2-3.5 2z'/><path d='M10 13v2.2c1.2.8 2.8.8 4 0V13'/></svg>
                            <span class='text-2xl font-bold'>AWAREX</span>
                        </a>
                        <form action='./courses/search' method='get' class='hidden sm:flex flex-1 max-w-xl min-w-0'>
                            <input name='q' type='search' placeholder='Search courses' autocomplete='off' class='bg-white text-text-secondary rounded-l'>
                            <button type='submit' class='btn btn-secondary rounded-none px-3 w-fit'>Search</button>
                        </form>
                        <a href='./courses.html' class='text-white text-sm hover:underline hidden sm:block'>Course Directory</a>
                    </header>

                    <main class='flex flex-col flex-1'>
                        <div class='max-w-6xl w-full mx-auto p-4 md:p-8 space-y-4'>
                            <div>
                                <h1>Course Directory</h1>
                                <p>Search results for: {q}</p>
                            </div>
                            {resultsBlock}
                            <div id='exploit-flag' class='hidden bg-white border-2 border-secondary rounded p-4 shadow-sm'>
                                <h3 class='text-primary'>Exploit confirmed</h3>
                                <p class='text-sm'>Your injected markup executed in this page. Copy the flag below and submit it.</p>
                                <code id='exploit-flag-value' class='block bg-background p-2 mt-2 text-sm text-primary break-all'></code>
                            </div>
                            <a href='./courses.html' class='link'>Back to course directory</a>
                        </div>
                    </main>

                    <footer class='bg-surface p-6'>
                        <h1 class='text-white text-center'>AWAREX University</h1>
                        <ul class='flex flex-col md:flex-row items-center justify-center md:space-x-4 my-4'>
                            <li><a href='#' class='text-white hover:underline'>Terms of Use</a></li>
                            <li><a href='#' class='text-white hover:underline'>Privacy Notice</a></li>
                            <li><a href='#' class='text-white hover:underline'>Contact</a></li>
                            <li><a href='#' class='text-white hover:underline'>About</a></li>
                        </ul>
                        <p class='text-[#b5c0d1] text-center'>&copy; 2026 AWAREX University. All rights reserved.</p>
                        <p class='text-[#b5c0d1] text-center text-xs mt-1'>Training lab environment. No real student records are used.</p>
                    </footer>
                    <script src='./js/reveal.js'></script>
                </body>
                </html>
            ";

            return Content(html, "text/html");
        }
    }
}
