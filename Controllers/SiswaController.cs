using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiswaController(ISiswaService siswaService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<SiswaResponseDto>> GetAll([FromQuery] string? kelas)
    {
        var result = siswaService.GetAll(kelas);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public ActionResult<SiswaResponseDto> GetById(int id)
    {
        var siswa = siswaService.GetById(id);
        if (siswa is null)
            return NotFound(new { message = $"Siswa dengan ID #{id} tidak ditemukan." });

        return Ok(siswa);
    }

    [HttpPost]
    public ActionResult<SiswaResponseDto> Create([FromBody] TambahSiswaDto dto)
    {
        var (data, error) = siswaService.Create(dto);
        if (error is not null)
        {
            return error.Contains("sudah terdaftar")
                ? Conflict(new { message = error })
                : BadRequest(new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = data!.Id }, data);
    }

    [HttpPatch("{id:int}")]
    public ActionResult<SiswaResponseDto> Update(int id, [FromBody] UpdateSiswaDto dto)
    {
        var updated = siswaService.Update(id, dto);
        if (updated is null)
            return NotFound(new { message = $"Siswa dengan ID #{id} tidak ditemukan." });

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = siswaService.Delete(id);
        if (!deleted)
            return NotFound(new { message = $"Siswa dengan ID #{id} tidak ditemukan." });

        return Ok(new { message = $"Siswa dengan ID #{id} berhasil dihapus." });
    }
}
