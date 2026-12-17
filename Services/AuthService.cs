using Fruvia.Api.Models;
using Fruvia.Api.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using System.Net.Mail;
namespace Fruvia.Api.Services;
public class Mailer(IConfiguration c,ILogger<Mailer> log){public async Task<bool> Send(string to,string subject,string body){try{using var smtp=new SmtpClient("smtp.gmail.com",587){EnableSsl=true,Credentials=new NetworkCredential(c["Mail:User"],c["Mail:Password"])};using var msg=new MailMessage(c["Mail:User"]!,to,subject,body);await smtp.SendMailAsync(msg);return true;}catch(Exception e){log.LogWarning("Email delivery failed: {Type}",e.GetType().Name);return false;}}}
public class AuthService(IConfiguration c,AppDb db,Mailer mail){public async Task<object> Session(User u,string provider){var sent=c.GetValue<bool>("Mail:Enabled") && !string.IsNullOrWhiteSpace(c["Mail:User"]) && !string.IsNullOrWhiteSpace(c["Mail:Password"]) && await mail.Send(u.Email!,"FRUVIA: nuevo inicio de sesión",$"Se inició sesión mediante {provider} a las {DateTimeOffset.UtcNow:O}. Si no fuiste tú, revisa tu cuenta.");db.LoginEvents.Add(new(){UserId=u.Id,Provider=provider,EmailSent=sent});await db.SaveChangesAsync();var token=new JwtSecurityToken("fruvia","fruvia-app",[new Claim("sub",u.Id.ToString())],expires:DateTime.UtcNow.AddHours(1),signingCredentials:new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(c["Jwt:Key"]!)),SecurityAlgorithms.HmacSha256));return new {accessToken=new JwtSecurityTokenHandler().WriteToken(token),expiresIn=3600,emailNotificationSent=sent,user=new {u.Id,u.FullName,u.Email,u.PhoneNumber,u.CanBuy,u.CanSell}};}}
