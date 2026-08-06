using System.Net;
using System.Text.Json;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace API.Middleware {
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger) {
        public async Task InvokeAsync(HttpContext context) {
            try {
                await next(context);
            }
            catch (DomainException ex) {
                await WriteJsonError(context, (int)HttpStatusCode.BadRequest, ex.Message);
            }
            catch (UnauthorizedAccessException ex) {
                await WriteJsonError(context, (int)HttpStatusCode.Unauthorized, ex.Message);
            }
            catch (KeyNotFoundException ex) {
                await WriteJsonError(context, (int)HttpStatusCode.NotFound, ex.Message);
            }
            catch (Exception ex) {
                // Loga a exceção completa no servidor mas nunca vaza stack trace ao cliente.
                logger.LogError(ex, "Erro não tratado em {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await WriteJsonError(context, (int)HttpStatusCode.InternalServerError,
                    "Ocorreu um erro interno. Tente novamente mais tarde.");
            }
        }

        private static async Task WriteJsonError(HttpContext context, int statusCode, string message) {
            if (context.Response.HasStarted) return;

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new { error = message }));
        }
    }
}
