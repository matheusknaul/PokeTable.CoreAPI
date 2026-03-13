using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Api.Controllers;

[ApiController]
[Consumes("application/json")]
[Produces("application/json")]
[Route("Email")]
public class AuthController : ControllerBase
{
    private readonly IEmailService _emailService;

    public EmailController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("SendEmailList")]
    public async Task<IActionResult> SendEmailList(SendEmailRequestDto dto)
    {
        var response = await _emailService.SendEmailsAsync(dto);

        if (response.TotalErrors > 0)
        {
            var emailsWithError = response.EmailsBatchResponses
                .Where(c => c.HasError)
                .Select(c => c.Email)
                .ToList();

            return StatusCode(207, new
            {
                Message = "Alguns emails não puderam ser enviados.",
                FailedEmails = emailsWithError,
                TotalSent = response.EmailsBatchResponses.Count - response.TotalErrors,
                TotalErrors = response.TotalErrors
            });
        }

        return Ok("Todos os emails foram enviados com sucesso.");
    }

    [HttpPost("SendEmail/{email}")]
    public async Task<IActionResult> SendEmail(string email, string emailFrom, string emailPassword)
    {
        var response = await _emailService.SendEmailAsync(email, emailFrom, emailPassword);

        if (response.HasError)
            return StatusCode(500, $"Erro ao tentar enviar o email: {response.MessageError}");

        return Ok("Email enviado com sucesso.");
    }

    [HttpPost("SendEmailsByApi")]
    public async Task<IActionResult> SendEmailsByApi(SendEmailsByApiRequestDto dto)
    {
        var response = await _emailService.SendEmailsByApiAsync(dto);

        if (response.TotalErrors > 0)
        {
            var emailsWithError = response.EmailsBatchResponses
                .Where(c => c.HasError)
                .Select(c => c.Email)
                .ToList();

            return StatusCode(207, new
            {
                Message = "Alguns emails não puderam ser enviados.",
                FailedEmails = emailsWithError,
                TotalSent = response.EmailsBatchResponses.Count - response.TotalErrors,
                TotalErrors = response.TotalErrors
            });
        }

        return Ok("Emails enviados com sucesso.");
    }

    [HttpPost("SyncEmails")]
    public async Task<IActionResult> SyncEmails()
    {
        var response = await _emailService.SyncsEmailsAwsAsync();

        if (response.TotalErrors > 0)
        {
            var leadsWithError = response.Leads
                .Where(c => c.HasError)
                .Select(c => c.Email)
                .ToList();

            return StatusCode(207, new
            {
                Message = "Alguns leads não puderam ser sincronizados.",
                Total = leadsWithError.Count
            });
        }

        return Ok("Leads atualizados com sucesso.");
    }

    [HttpPost("SendEmailsOnDemand")]
    public async Task<IActionResult> SendEmailsOnDemand(SendEmailsOnDemandAsyncDto dto)
    {
        var response = await _emailService.SendEmailsOnDemandAsync(dto);

        if (response.TotalErrors > 0)
        {
            var emailsWithError = response.EmailsBatchResponses
                .Where(c => c.HasError)
                .Select(c => c.Email)
                .ToList();

            return StatusCode(207, new
            {
                Message = "Alguns emails não puderam ser enviados.",
                FailedEmails = emailsWithError,
                TotalSent = response.EmailsBatchResponses.Count - response.TotalErrors,
                TotalErrors = response.TotalErrors
            });
        }

        return Ok("Emails enviados com sucesso.");
    }

}