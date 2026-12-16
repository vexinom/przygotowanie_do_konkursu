using System.Globalization;
using System.Net;
using Backend.DTOs;
using Backend.Exceptions;
using FluentEmail.Core;

namespace Backend.Services;

public class EmailService : IEmailService
{
    private readonly IFluentEmail _email;

    public EmailService(IFluentEmail email)
    {
        _email = email;
    }

    public async Task SendPasswordResetEmail(string email, string resetLink)
    {
        var response = await _email
            .To(email)
            .Subject("Reset hasła")
            .Body($"""
                <h2>Resetowanie hasła</h2>
                <p>Otrzymaliśmy prośbę o zresetowanie hasła do Twojego konta.</p>
                <p>Kliknij poniższy link, aby ustawić nowe hasło:</p>
                <a href="{resetLink}">Zresetuj hasło</a>
                <p>Jeśli nie prosiłeś o resetowanie hasła, zignoruj tę wiadomość.</p>
                """, isHtml: true)
            .SendAsync();

        if (!response.Successful)
        {
            throw new EmailSendException(
                $"Nie udało się wysłać emaila: {string.Join(", ", response.ErrorMessages)}"
            );
        }
    }

    public async Task SendConfirmationEmail(string email, string confirmEmailLink)
    {
        var response = await _email
            .To(email)
            .Subject("Potwierdź adres e-mail")
            .Body($"""
                <h2>Potwierdzenie adresu email</h2>
                <p>Cieszymy się, że dołączasz do nas</p>
                <p>Kliknij poniższy link, aby potwierdzić swój email:</p>
                <a href="{confirmEmailLink}">Potwierdź</a>
                <p>Jeśli nie zakładałeś konta, zignoruj tę wiadomość.</p>
                """, isHtml: true)
            .SendAsync();

        if (!response.Successful)
        {
            throw new EmailSendException(
                $"Nie udało się wysłać emaila: {string.Join(", ", response.ErrorMessages)}"
            );
        }
    }

// przypomnienia o zadaniach ========================================================

    internal static string FormatReminderEmail(string assignmentLink, AssignmentReminderDto dto)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");
        var deadline = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, zone)
            .ToString("d MMMM yyyy 'o godz.' HH:mm", CultureInfo.GetCultureInfo("pl-PL"));
        var description = string.IsNullOrWhiteSpace(dto.Description)
            ? string.Empty
            : $"<p>{WebUtility.HtmlEncode(dto.Description).ReplaceLineEndings("<br>")}</p>";

        return $"""
            <h2>{WebUtility.HtmlEncode(dto.Title)}</h2>
            <p>Grupa <strong>{WebUtility.HtmlEncode(dto.GroupName)}</strong></p>
            {description}
            <p>Termin rozwiązania upływa <strong>{deadline}</strong> (czas polski).</p>
            <p>Rozwiązane zadania: <strong>{dto.SolvedProblems} z {dto.TotalProblems}</strong><br>
            Pozostało do rozwiązania: <strong>{dto.RemainingProblems}</strong></p>
            <p><a href="{WebUtility.HtmlEncode(assignmentLink)}">Otwórz zadanie w MathScroll</a></p>
            """;
    }

    public async Task SendReminderEmail(string email, string AssignmentLink, AssignmentReminderDto dto)
    {
        var response = await _email
            .To(email)
            .Subject("MathScroll – przypomnienie o terminie zadania")
            .Body(FormatReminderEmail(AssignmentLink, dto), isHtml: true)
            .SendAsync();

        if (!response.Successful)
        {
            throw new EmailSendException(
                $"Nie udało się wysłać emaila: {string.Join(", ", response.ErrorMessages)}"
            );
        }
    }
}