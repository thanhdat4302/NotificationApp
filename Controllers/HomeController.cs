using Microsoft.AspNetCore.Mvc;
using NotificationApp.Models;
using System.Net;
using System.Net.Mail;
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;

namespace NotificationApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(NotificationModel model)
        {
            string result = "";
            try
            {
                if (model.Channel == "email")
                {
                    // Отправка Email
                    var smtpClient = new SmtpClient(_configuration["NotificationSettings:EmailHost"])
                    {
                        Port = int.Parse(_configuration["NotificationSettings:EmailPort"]),
                        Credentials = new NetworkCredential(
                            _configuration["NotificationSettings:EmailUser"],
                            _configuration["NotificationSettings:EmailPassword"]),
                        EnableSsl = true,
                    };

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_configuration["NotificationSettings:EmailUser"]),
                        Subject = model.Subject,
                        Body = model.Message,
                        IsBodyHtml = true,
                    };
                    mailMessage.To.Add(model.Recipient);

                    // Прикрепление файла
                    if (model.Attachment != null && model.Attachment.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            await model.Attachment.CopyToAsync(ms);
                            ms.Position = 0;
                            mailMessage.Attachments.Add(new Attachment(ms, model.Attachment.FileName));
                        }
                    }

                    await smtpClient.SendMailAsync(mailMessage);
                    result = "Успешно отправлено по Email!";
                }
                else if (model.Channel == "telegram")
                {
                    // Отправка Telegram
                    string botToken = _configuration["NotificationSettings:TelegramBotToken"];
                    string chatId = model.Recipient;
                    string text = $"{model.Subject}\n{model.Message}";

                    using var httpClient = new HttpClient();
                    string url = $"https://api.telegram.org/bot{botToken}/sendMessage?chat_id={chatId}&text={text}";
                    var response = await httpClient.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                        result = "Успешно отправлено в Telegram!";
                    else
                        result = "Ошибка отправки в Telegram.";
                }

                // Журналирование
                System.IO.File.AppendAllText("logs.txt", $"[{System.DateTime.Now}] Канал: {model.Channel} | Получатель: {model.Recipient} | Статус: {result}\n");

                ViewBag.Result = result;
            }
            catch (System.Exception ex)
            {
                ViewBag.Result = $"Ошибка: {ex.Message}";
                System.IO.File.AppendAllText("logs.txt", $"[{System.DateTime.Now}] Канал: {model.Channel} | Получатель: {model.Recipient} | Ошибка: {ex.Message}\n");
            }

            return View(model);
        }
    }
} 