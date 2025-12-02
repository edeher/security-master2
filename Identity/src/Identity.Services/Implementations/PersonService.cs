using AutoMapper;
using Azure.Core;
using Identity.Dto.Requests;
using Identity.Dto.Responses;
using Identity.Entities;
using Identity.Repositories.Abstractions;
using Identity.Services.Abstractions;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;

namespace Identity.Services.Implementations
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository repository;
        private readonly ILogger<PersonService> logger;
        private readonly IMapper mapper;

        public PersonService(IPersonRepository repository, ILogger<PersonService> logger, IMapper mapper)
        {
            this.repository = repository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public async Task<BaseResponseGeneric<int>> AddAsync(PersonRequestDto request)
        {
            var response = new BaseResponseGeneric<int>();
            try
            {
                response.Data = await repository.AddAsync(mapper.Map<Person>(request));
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrio un error al guardar los datos";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponseGeneric<PersonResponseDto>> GetPersonById(int id)
        {
            var response = new BaseResponseGeneric<PersonResponseDto>();
            try
            {
                var person = await repository.GetAsync(id);

                if (person is null)
                {
                    response.ErrorMessage = $"La persona con el id {id} no existe";
                    return response;
                }
                response.Data = new PersonResponseDto()
                { Id = person.Id, Email = person.Email, FullName = person.FullName, Status = person.Status };
                response.Success = response.Data != null;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al obtener la información";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
    }
}
