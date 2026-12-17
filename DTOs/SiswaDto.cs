namespace SchoolApi.DTOs;

public record TambahSiswaDto (
    string Nis,
    string Nama,
    string Kelas,
    string? Jurusan
);

public record UpdateSiswaDto (
    string? Nis,
    string? Nama,
    string? Kelas,
    string? Jurusan
);

public record SiswaResponseDto (
    int Id,
    string Nis,
    string Nama,
    string Kelas,
    string? Jurusan
);
