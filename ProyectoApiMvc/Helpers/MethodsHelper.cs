using System;
using System.Net.Mail;

namespace ProyectoApiMvc.Helpers;

public class MethodsHelper
{
    public static bool SendMail(string to, string subject, string body)
    {
        try{
            SmtpClient client = new SmtpClient(
                /*_configuration["Smtp:Host"],
                int.Parse(_configuration["Smtp:Port"])*/
                // "in-v3.mailjet.com",
                // 588
                "smtp.hostinger.com",
                587
            );
            client.Timeout = 20000;
            client.EnableSsl = true;
            client.Credentials = new System.Net.NetworkCredential(
                // "5433ad56caac4c0e883ca34e1eb6ba29",
                // "e77f7065e62b55dfc3b089fa097bc721"
                "testmail@jams797.com",
                "Clase-12345678"
            );

            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("testmail@jams797.com");
            mailMessage.To.Add(to); // To - CC - Bcc
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;

            client.Send(mailMessage);

            return true;
        }catch(Exception ex)
        {
            return false;
        }
    }
}
