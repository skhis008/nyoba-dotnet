namespace SchoolApi.Models;

public class Siswa
{
    public int Id { get; set; }
    public string Nis { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public string Kelas { get; set; } = string.Empty;
    public string? Jurusan { get; set; }
}
