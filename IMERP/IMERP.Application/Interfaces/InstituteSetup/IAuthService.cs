using IMERP.Application.DTOs.InstitueSetup.RequestDTO;
using IMERP.Application.DTOs.InstitueSetup.ResponseDTO;
using Shared.Base.Wrapper;

namespace IMERP.Application.Interfaces.InstituteSetup
{
    public interface IAuthService
    {
        Task<DataWrapper<LoginResponseDTO>> Login(LoginRequestDTO dto);
    }
}