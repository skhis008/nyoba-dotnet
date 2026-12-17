using SchoolApi.DTOs;

namespace SchoolApi.Services;

public interface ISiswaService
{
    IEnumerable<SiswaResponseDto> GetAll(string? kelas);
    SiswaResponseDto? GetById(int id);
    (SiswaResponseDto? Data, string? Error) Create(TambahSiswaDto dto);
    SiswaResponseDto? Update(int id, UpdateSiswaDto dto);
    bool Delete(int id);
}
