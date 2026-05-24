using apbd_tut_8_s33636.DTOs;
using apbd_tut_8_s33636.Entities;

namespace apbd_tut_8_s33636.Services;

public interface IDbService
{
    public Task<List<PCResponseDto>> GetPCs();
    public Task<PCComponentsDto> GetPC(int id);
    
    public Task<PCResponseDto> addPC(CreatePCDto pc);
    
    public Task<PCResponseDto> editPC(int id,EditPCDto pc);
    
    public Task deletePC(int id);
}