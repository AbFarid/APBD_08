using APBD_08.DTOs;

namespace APBD_08.Services;

public interface IPCService {
    Task<IEnumerable<PCResponseDto>> GetAllAsync();
    Task<PCWithComponentsDto?> GetByIdWithComponentsAsync(int id);
    Task<PCResponseDto> CreateAsync(PCRequestDto dto);
    Task<PCResponseDto?> UpdateAsync(int id, PCRequestDto dto);
    Task<bool> DeleteAsync(int id);
}