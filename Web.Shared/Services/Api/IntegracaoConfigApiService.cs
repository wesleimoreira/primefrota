using System.Net.Http.Json;
using Application.DTOs.Integracoes;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class IntegracaoConfigApiService(HttpClient httpClient, ILogger<IntegracaoConfigApiService> logger) : IIntegracaoConfigApiService {
        public async Task<List<ConfiguracaoIntegracaoDto>> GetAllAsync() {
            try {
                HttpResponseMessage response = await httpClient.GetAsync("api/integracoes");
                if (!response.IsSuccessStatusCode) {
                    logger.LogWarning("Erro ao buscar integrações. Status: {StatusCode}", response.StatusCode);
                    return [];
                }
                return await response.Content.ReadFromJsonAsync<List<ConfiguracaoIntegracaoDto>>() ?? [];
            }
            catch (Exception ex) {
                logger.LogError(ex, "Exceção ao buscar integrações");
                return [];
            }
        }

        public async Task<ConfiguracaoIntegracaoDto?> GetByTipoAsync(TipoIntegracao tipo) {
            try {
                HttpResponseMessage response = await httpClient.GetAsync($"api/integracoes/{tipo}");
                if (!response.IsSuccessStatusCode) {
                    logger.LogWarning("Integração {Tipo} não encontrada. Status: {StatusCode}", tipo, response.StatusCode);
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<ConfiguracaoIntegracaoDto>();
            }
            catch (Exception ex) {
                logger.LogError(ex, "Exceção ao buscar integração {Tipo}", tipo);
                return null;
            }
        }

        public async Task<ApiResult> SalvarAsync(SalvarIntegracaoDto dto) {
            try {
                HttpResponseMessage response = await httpClient.PutAsJsonAsync("api/integracoes", dto);
                var result = await response.ToApiResultAsync();
                if (!result.Success)
                    logger.LogError("Erro ao salvar integração {Tipo}. Status: {StatusCode}", dto.Tipo, response.StatusCode);
                return result;
            }
            catch (Exception ex) {
                logger.LogError(ex, "Exceção ao salvar integração {Tipo}", dto.Tipo);
                return ApiResult.Fail("Erro de conexão.");
            }
        }

        public async Task<TesteIntegracaoResultDto?> TestarAsync(TipoIntegracao tipo) {
            try {
                HttpResponseMessage response = await httpClient.PostAsync($"api/integracoes/{tipo}/testar", new StringContent(string.Empty));
                if (!response.IsSuccessStatusCode) {
                    string content = await response.Content.ReadAsStringAsync();
                    logger.LogError("Erro ao testar integração {Tipo}. Status: {StatusCode}. Resposta: {Content}", 
                        tipo, response.StatusCode, content);
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<TesteIntegracaoResultDto>();
            }
            catch (Exception ex) {
                logger.LogError(ex, "Exceção ao testar integração {Tipo}", tipo);
                return null;
            }
        }
    }
}
