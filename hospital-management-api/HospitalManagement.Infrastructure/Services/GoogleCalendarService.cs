using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Configuration;
using HospitalManagement.Application.DTOs.GoogleCalendar;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces.Repositories;

namespace HospitalManagement.Infrastructure.Services
{
    public class GoogleCalendarService : IGoogleCalendarService
    {
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _redirectUri;
        private readonly string _applicationName;
        private readonly IGoogleCalendarTokenRepository _tokenRepository;
        private readonly HospitalManagement.Infrastructure.Data.HospitalContext _context;

        private static readonly string[] Scopes = { CalendarService.Scope.Calendar };

        public GoogleCalendarService(
            IConfiguration configuration,
            IGoogleCalendarTokenRepository tokenRepository,
            HospitalManagement.Infrastructure.Data.HospitalContext context)
        {
            _clientId = configuration["GoogleCalendar:ClientId"] ?? string.Empty;
            _clientSecret = configuration["GoogleCalendar:ClientSecret"] ?? string.Empty;
            _redirectUri = configuration["GoogleCalendar:RedirectUri"] ?? "http://localhost:5254/googlecalendar/callback";
            _applicationName = configuration["GoogleCalendar:ApplicationName"] ?? "MediCore Hospital Management";
            _tokenRepository = tokenRepository;
            _context = context;
        }

        public string GetAuthorizationUrl(int doctorId)
        {
            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = _clientId,
                    ClientSecret = _clientSecret
                },
                Scopes = Scopes,
            });

            return flow.CreateAuthorizationCodeRequest(_redirectUri + $"?doctorId={doctorId}").Build().ToString();
        }

        public async Task<GoogleCalendarTokenDto> ExchangeCodeForTokenAsync(string code, int doctorId, CancellationToken cancellationToken = default)
        {
            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = _clientId,
                    ClientSecret = _clientSecret
                },
                Scopes = Scopes,
            });

            var tokenResponse = await flow.ExchangeCodeForTokenAsync(
                doctorId.ToString(),
                code,
                _redirectUri + $"?doctorId={doctorId}",
                cancellationToken);

            // Store or update token in database
            var existing = await _tokenRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
            if (existing != null)
            {
                existing.AccessToken = tokenResponse.AccessToken;
                existing.RefreshToken = tokenResponse.RefreshToken ?? existing.RefreshToken;
                existing.ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresInSeconds ?? 3600);
                existing.UpdatedDate = DateTime.UtcNow;
                _context.GoogleCalendarTokens.Update(existing);
            }
            else
            {
                var newToken = new GoogleCalendarToken
                {
                    DoctorId = doctorId,
                    AccessToken = tokenResponse.AccessToken,
                    RefreshToken = tokenResponse.RefreshToken ?? string.Empty,
                    ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresInSeconds ?? 3600),
                    CreatedDate = DateTime.UtcNow
                };
                await _context.GoogleCalendarTokens.AddAsync(newToken, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return new GoogleCalendarTokenDto
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken ?? string.Empty,
                ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresInSeconds ?? 3600)
            };
        }

        private async Task<UserCredential> GetCredentialAsync(int doctorId, CancellationToken cancellationToken)
        {
            var tokenData = await _tokenRepository.GetByDoctorIdAsync(doctorId, cancellationToken)
                ?? throw new InvalidOperationException("Doctor has not connected Google Calendar.");

            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = _clientId,
                    ClientSecret = _clientSecret
                },
                Scopes = Scopes,
            });

            var token = new TokenResponse
            {
                AccessToken = tokenData.AccessToken,
                RefreshToken = tokenData.RefreshToken,
                ExpiresInSeconds = (long)(tokenData.ExpiresAt - DateTime.UtcNow).TotalSeconds
            };

            var credential = new UserCredential(flow, doctorId.ToString(), token);

            // Refresh if expired
            if (tokenData.ExpiresAt <= DateTime.UtcNow.AddMinutes(5))
            {
                if (await credential.RefreshTokenAsync(cancellationToken))
                {
                    tokenData.AccessToken = credential.Token.AccessToken;
                    tokenData.ExpiresAt = DateTime.UtcNow.AddSeconds(credential.Token.ExpiresInSeconds ?? 3600);
                    tokenData.UpdatedDate = DateTime.UtcNow;
                    _context.GoogleCalendarTokens.Update(tokenData);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }

            return credential;
        }

        private async Task<CalendarService> GetCalendarServiceAsync(int doctorId, CancellationToken cancellationToken)
        {
            var credential = await GetCredentialAsync(doctorId, cancellationToken);
            return new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = _applicationName,
            });
        }

        public async Task<string?> CreateAppointmentEventAsync(
            int doctorId, string patientName, string doctorName,
            DateTime startTime, int durationMinutes, string? reason,
            CancellationToken cancellationToken = default)
        {
            if (!await IsDoctorConnectedAsync(doctorId, cancellationToken))
                return null;

            var service = await GetCalendarServiceAsync(doctorId, cancellationToken);

            var calendarEvent = new Event
            {
                Summary = $"Appointment: {patientName} with {doctorName}",
                Description = reason ?? "Hospital appointment",
                Start = new EventDateTime
                {
                    DateTime = startTime,
                    TimeZone = "Africa/Johannesburg"
                },
                End = new EventDateTime
                {
                    DateTime = startTime.AddMinutes(durationMinutes),
                    TimeZone = "Africa/Johannesburg"
                },
                Reminders = new Event.RemindersData
                {
                    UseDefault = false,
                    Overrides = new[]
                    {
                        new EventReminder { Method = "popup", Minutes = 24 * 60 },
                        new EventReminder { Method = "popup", Minutes = 60 },
                    }
                }
            };

            var request = service.Events.Insert(calendarEvent, "primary");
            var createdEvent = await request.ExecuteAsync(cancellationToken);
            return createdEvent.Id;
        }

        public async Task UpdateAppointmentEventAsync(
            int doctorId, string googleEventId,
            string patientName, string doctorName,
            DateTime startTime, int durationMinutes, string? reason,
            CancellationToken cancellationToken = default)
        {
            if (!await IsDoctorConnectedAsync(doctorId, cancellationToken))
                return;

            var service = await GetCalendarServiceAsync(doctorId, cancellationToken);

            var existingEvent = await service.Events.Get("primary", googleEventId).ExecuteAsync(cancellationToken);
            existingEvent.Summary = $"Appointment: {patientName} with {doctorName}";
            existingEvent.Description = reason ?? "Hospital appointment";
            existingEvent.Start = new EventDateTime
            {
                DateTime = startTime,
                TimeZone = "Africa/Johannesburg"
            };
            existingEvent.End = new EventDateTime
            {
                DateTime = startTime.AddMinutes(durationMinutes),
                TimeZone = "Africa/Johannesburg"
            };

            await service.Events.Update(existingEvent, "primary", googleEventId).ExecuteAsync(cancellationToken);
        }

        public async Task DeleteAppointmentEventAsync(int doctorId, string googleEventId, CancellationToken cancellationToken = default)
        {
            if (!await IsDoctorConnectedAsync(doctorId, cancellationToken))
                return;

            var service = await GetCalendarServiceAsync(doctorId, cancellationToken);
            await service.Events.Delete("primary", googleEventId).ExecuteAsync(cancellationToken);
        }

        public async Task<bool> IsDoctorConnectedAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return await _tokenRepository.ExistsForDoctorAsync(doctorId, cancellationToken);
        }

        public async Task DisconnectAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            var token = await _tokenRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
            if (token != null)
            {
                _context.GoogleCalendarTokens.Remove(token);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
