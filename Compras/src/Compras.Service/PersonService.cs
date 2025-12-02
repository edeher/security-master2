using Compras.Entities;
using System.Text.Json;
using Compras.Dto;
using Compras.Entities.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Compras.Service
{
    public class PersonService : IPersonService
    {
        private readonly HttpClient httpClient;
        private readonly IOptions<AppSettings> options;
        private readonly ILogger<PersonService> logger;

        public PersonService(HttpClient httpClient, IOptions<AppSettings> options, ILogger<PersonService> logger)
        {
            this.httpClient = httpClient;
            this.options = options;
            this.logger = logger;
        }

        public async Task<BaseResponseGeneric<int>> AddAsync(PersonRequestDto request)
        {
            try
            {
                // Construcción de la URL del endpoint
                var requestUrl = $"{options.Value.Jwt.Issuer.TrimEnd('/')}/api/persons/Register";

                // Serialización del objeto RegisterRequestDto a JSON
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json"
                );

                //Envío del POST
                var response = await httpClient.PostAsync(requestUrl, content);

                // Verificación del código de estado
                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    logger.LogError("Error al registrar el usuario: {StatusCode}, Detalle: {ErrorMessage}",
                                    response.StatusCode, errorMessage);

                    return new BaseResponseGeneric<int>
                    {
                        Success = false,
                        ErrorMessage = $"Error al registrar Persona: {response.StatusCode}",
                       Data = 0
                    };
                }

                // Deserialización de la respuesta
                var jsonString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<BaseResponseGeneric<int>>(jsonString,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result == null || !result.Success)
                {
                    logger.LogWarning("La API respondió con un error al registrar Persona.");
                    return new BaseResponseGeneric<int>
                    {
                        Success = false,
                        ErrorMessage = "Error en la respuesta de la API.",
                       Data = 0
                    };
                }

                return result;
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Error de red al intentar registrar Persona.");
                return new BaseResponseGeneric<int>
                {
                    Success = false,
                    ErrorMessage = "Error de red al intentar conectar con el API.",
                   Data = 0
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error inesperado al intentar registrar Persona.");
                return new BaseResponseGeneric<int>
                {
                    Success = false,
                    ErrorMessage = "Error inesperado, consulte con el administrador.",
                    Data = 0
                };
            }


        }

        public async Task<BaseResponseGeneric<Person>> GetPersonaAsync(int id)
        {
            try
            {
                // Construcción de la URL dinámica
                var requestUrl = $"{options.Value.Jwt.Issuer.TrimEnd('/')}/api/persons/{id}";

                // Llamada al API
                var response = await httpClient.GetAsync(requestUrl);

                // Verificación del código de estado
                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    logger.LogError("Error al obtener persona: {StatusCode}, Detalle: {ErrorMessage}",
                                    response.StatusCode, errorMessage);

                    // Puedes retornar un objeto BaseResponseGeneric indicando el error
                    return new BaseResponseGeneric<Person>
                    {
                        Success = false,
                        ErrorMessage = $"Error al obtener persona: {response.StatusCode}",
                        Data = null
                    };
                }

                // Deserialización
                var jsonString = await response.Content.ReadAsStringAsync();
                var persona = JsonSerializer.Deserialize<BaseResponseGeneric<Person>>(jsonString,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (persona == null)
                {
                    logger.LogWarning("La respuesta no contenía datos válidos.");
                    return new BaseResponseGeneric<Person>
                    {
                        Success = false,
                        ErrorMessage = "La respuesta no contenía datos válidos.",
                        Data = null
                    };
                }

                return persona;
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Error de red al intentar obtener la persona.");
                return new BaseResponseGeneric<Person>
                {
                    Success = false,
                    ErrorMessage = "Error de red al intentar conectar con el API.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error inesperado al intentar obtener la persona.");
                return new BaseResponseGeneric<Person>
                {
                    Success = false,
                    ErrorMessage = "Error inesperado.",
                    Data = null
                };
            }
        }
        public async Task<BaseResponseGeneric<RegisterUserResponseDto>> RegisterUserAsync(RegisterUserRequestDto registerRequest)
        {
            try
            {
                // Construcción de la URL del endpoint
                var requestUrl = $"{options.Value.Jwt.Issuer.TrimEnd('/')}/api/users/register";

                // Serialización del objeto RegisterRequestDto a JSON
                var content = new StringContent(
                    JsonSerializer.Serialize(registerRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                //Envío del POST
                var response = await httpClient.PostAsync(requestUrl, content);

                // Verificación del código de estado
                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    logger.LogError("Error al registrar el usuario: {StatusCode}, Detalle: {ErrorMessage}",
                                    response.StatusCode, errorMessage);

                    return new BaseResponseGeneric<RegisterUserResponseDto>
                    {
                        Success = false,
                        ErrorMessage = $"Error al registrar el usuario: {response.StatusCode}",
                        Data = null
                    };
                }

                // Deserialización de la respuesta
                var jsonString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<BaseResponseGeneric<RegisterUserResponseDto>>(jsonString,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result == null || !result.Success)
                {
                    logger.LogWarning("La API respondió con un error al registrar el usuario.");
                    return new BaseResponseGeneric<RegisterUserResponseDto>
                    {
                        Success = false,
                        ErrorMessage = "Error en la respuesta de la API.",
                        Data = null
                    };
                }

                return result;
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Error de red al intentar registrar el usuario.");
                return new BaseResponseGeneric<RegisterUserResponseDto>
                {
                    Success = false,
                    ErrorMessage = "Error de red al intentar conectar con el API.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error inesperado al intentar registrar el usuario.");
                return new BaseResponseGeneric<RegisterUserResponseDto>
                {
                    Success = false,
                    ErrorMessage = "Error inesperado, consulte con el administrador.",
                    Data = null
                };
            }
        }
    }
}
