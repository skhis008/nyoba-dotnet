namespace SchoolApi.Models;

public class Siswa
{
    public int Id { get; set; }
    public string Nis { get; set; }
    public string Nama { get; set; }
    public string Kelas { get; set; }
    public string? Jurusan { get; set; }
}

public record TambahsiswaDto (
    string Nis,
    string Nama,
    string Kelas,
    string? Jurusan
);

public record UpdateDataSiswaDto(
    string? Nis,
    string? Nama,
    string? Kelas,
    string? Jurusan
);
