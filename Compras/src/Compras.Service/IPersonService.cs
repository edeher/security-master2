using Compras.Dto;
using Compras.Entities;

namespace Compras.Service;

public interface IPersonService
{
    Task<BaseResponseGeneric<Person>> GetPersonaAsync(int id);
    Task<BaseResponseGeneric<RegisterUserResponseDto>> RegisterUserAsync(RegisterUserRequestDto registerRequest);
    Task<BaseResponseGeneric<int>> AddAsync(PersonRequestDto request);
}