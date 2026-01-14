namespace ASPnetS
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.UseStaticFiles();

            app.MapGet("/", async (HttpContext context) =>
            {
                context.Response.Redirect("/index.html");
                return;
            });

            app.MapGet("/info", async (HttpContext context) =>
            {
                var filePath = Path.Combine(app.Environment.WebRootPath, "info.txt");

                if (!File.Exists(filePath))
                {
                    context.Response.StatusCode = 404;
                    await context.Response.WriteAsync("Файл info.txt не знайдено!");
                    return;
                }

                var content = await File.ReadAllTextAsync(filePath);

                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync($@"
        <!DOCTYPE html>
        <html lang='uk'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Інформація з файлу</title>
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    max-width: 800px;
                    margin: 50px auto;
                    padding: 20px;
                    line-height: 1.6;
                }}
                h1 {{
                    color: #dc3545;
                    border-bottom: 2px solid #dc3545;
                    padding-bottom: 10px;
                }}
                .content {{
                    background-color: #f8f9fa;
                    padding: 20px;
                    border-radius: 5px;
                    white-space: pre-wrap;
                    font-family: 'Courier New', monospace;
                }}
                a {{
                    display: inline-block;
                    margin-top: 20px;
                    padding: 10px 20px;
                    background-color: #dc3545;
                    color: white;
                    text-decoration: none;
                    border-radius: 5px;
                }}
                a:hover {{
                    background-color: #c82333;
                }}
            </style>
        </head>
        <body>
            <h1>Інформація з файлу info.txt</h1>
            <div class='content'>{content}</div>
            <a href='/'>Повернутися на головну сторінку</a>
        </body>
        </html>
    ");
            });

            app.MapGet("/random", async (HttpContext context) =>
            {
                var random = new Random();
                var randomNumber = random.Next(1, 101);

                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync($@"
        <!DOCTYPE html>
        <html lang='uk'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Випадкове число</title>
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    max-width: 800px;
                    margin: 50px auto;
                    padding: 20px;
                    line-height: 1.6;
                    text-align: center;
                }}
                h1 {{
                    color: #ffc107;
                    margin-bottom: 30px;
                }}
                .number {{
                    font-size: 72px;
                    font-weight: bold;
                    color: #ffc107;
                    text-shadow: 2px 2px 4px rgba(0,0,0,0.3);
                    margin: 30px 0;
                }}
                a {{
                    display: inline-block;
                    margin: 20px 10px;
                    padding: 10px 20px;
                    background-color: #ffc107;
                    color: #212529;
                    text-decoration: none;
                    border-radius: 5px;
                    font-weight: bold;
                }}
                a:hover {{
                    background-color: #e0a800;
                }}
                .refresh {{
                    background-color: #17a2b8;
                    color: white;
                }}
                .refresh:hover {{
                    background-color: #138496;
                }}
            </style>
        </head>
        <body>
            <h1>Випадкове число</h1>
            <p>Ось згенероване випадкове число від 1 до 100:</p>
            <div class='number'>{randomNumber}</div>
            <div>
                <a href='javascript:location.reload()' class='refresh'>Згенерувати нове число</a>
                <a href='/'>Повернутися на головну</a>
            </div>
            <p style='margin-top: 30px; color: #666;'>
                Число генерується за допомогою класу Random у C# при кожному запиті.
            </p>
        </body>
        </html>
    ");
            });

            app.Run();
        }
    }
}
