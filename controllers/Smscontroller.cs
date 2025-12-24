using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace NotificationService.Controllers; 

[ApiController]
[Route("api/[controller]")] 
public class SmsController : ControllerBase 
{
    private readonly string accountSid;
    private readonly string authToken;
    private readonly string fromPhone;
    
    public SmsController(IConfiguration configuration)
    { 
        accountSid = configuration["Twilio:AccountSid"] ?? throw new InvalidOperationException("Twilio Account SID is not configured.");
        authToken = configuration["Twilio:AuthToken"] ?? throw new InvalidOperationException("Twilio Auth Token is not configured.");
        fromPhone = configuration["Twilio:PhoneNumber"] ?? throw new InvalidOperationException("Twilio Phone Number is not configured.");
    }
    
    [HttpPost("send")] 
    public async Task<IActionResult> SendSms([FromBody] SmsRequest request) 
    { 
        if (!ModelState.IsValid) 
        { 
            return BadRequest(ModelState); 
        } 
        
        try 
        { 
            TwilioClient.Init(accountSid, authToken); 
            
            var message = await MessageResource.CreateAsync(to: new PhoneNumber(request.PhoneNumber), 
                from: new PhoneNumber(fromPhone), 
                body: request.Message); 
            
            return Ok(new { message.Sid }); 
        } 
        catch 
        { 
            return StatusCode(500, new { error = "An error occurred while sending the SMS." }); 
        } 
    } 
} 

public class SmsRequest 
{ 
    [Required] 
    [Phone] 
    public string PhoneNumber { get; set; } = default!; 
    
    [Required] 
    [StringLength(1600, ErrorMessage = "Message cannot exceed 1600 characters.")] 
    public string Message { get; set; } = default!; 
}