using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Services;

public class SiswaService : ISiswaService
{
    private readonly List<Siswa> _daftarSiswa =
    [
        new() { Id = 1, Nis = "2026001", Nama = "Budi Santoso", Kelas = "XII IPA 1", Jurusan = "IPA" },
        new() { Id = 2, Nis = "2026002", Nama = "Siti Aminah", Kelas = "XI RPL 2", Jurusan = "RPL" }
    ];
    private int _idCounter = 3;

    public IEnumerable<SiswaResponseDto> GetAll(string? kelas)
    {
        var query = string.IsNullOrWhiteSpace(kelas)
            ? _daftarSiswa
            : _daftarSiswa.Where(s => s.Kelas.Contains(kelas, StringComparison.OrdinalIgnoreCase));

        return query.Select(MapToResponse);
    }

    public SiswaResponseDto? GetById(int id)
    {
        var siswa = _daftarSiswa.FirstOrDefault(s => s.Id == id);
        return siswa is null ? null : MapToResponse(siswa);
    }

    public (SiswaResponseDto? Data, string? Error) Create(TambahSiswaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nis) ||
            string.IsNullOrWhiteSpace(dto.Nama) ||
            string.IsNullOrWhiteSpace(dto.Kelas))
        {
            return (null, "NIS, Nama, dan Kelas wajib diisi.");
        }

        if (_daftarSiswa.Any(s => s.Nis == dto.Nis))
        {
            return (null, $"Siswa dengan NIS {dto.Nis} sudah terdaftar.");
        }

        var siswaBaru = new Siswa
        {
            Id = _idCounter++,
            Nis = dto.Nis,
            Nama = dto.Nama,
            Kelas = dto.Kelas,
            Jurusan = dto.Jurusan
        };

        _daftarSiswa.Add(siswaBaru);
        return (MapToResponse(siswaBaru), null);
    }

    public SiswaResponseDto? Update(int id, UpdateSiswaDto dto)
    {
        var siswa = _daftarSiswa.FirstOrDefault(s => s.Id == id);
        if (siswa is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.Nis)) siswa.Nis = dto.Nis;
        if (!string.IsNullOrWhiteSpace(dto.Nama)) siswa.Nama = dto.Nama;
        if (!string.IsNullOrWhiteSpace(dto.Kelas)) siswa.Kelas = dto.Kelas;
        if (dto.Jurusan is not null) siswa.Jurusan = dto.Jurusan;

        return MapToResponse(siswa);
    }

    public bool Delete(int id)
    {
        return _daftarSiswa.RemoveAll(s => s.Id == id) > 0;
    }

    private static SiswaResponseDto MapToResponse(Siswa s) =>
        new(s.Id, s.Nis, s.Nama, s.Kelas, s.Jurusan);
}
