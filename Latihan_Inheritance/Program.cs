Siswa siswaObj = new Siswa("Belpa", "Belpa@gmail.com", "12345", "siswa", "XPG1");
Guru guruObj = new Guru("Belpa", "BelpaGuru@gmail.com", "676767", "Guru", "MTK");

siswaObj.TampilkanInfo();
siswaObj.SubmitTugas();

Console.WriteLine();

guruObj.TampilkanInfo();
guruObj.NilaiTugas();


public class User
{
    public string nama;
    public string email;
    public string password;
    public string role;

public User(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }

    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {nama} | Role: {role}");
    }

}

class Siswa : User
{
    public string ClassName;


    public Siswa(string nama, string email, string password, string role, string className) : base(nama, email, password, role)
    {
        ClassName = className;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"{nama} dari kelas {ClassName} Sudah Mengumpulkan Tugas");
    }

   
}
 class Guru : User
    {
        public string Mapel;

        public Guru (string nama, string email, string password, string role, string Mapel) : base(nama, email, password, role)
        {
            Mapel = Mapel;
        }
    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {nama} Telah Menilai Semua Tugas {Mapel}");
    }
    }

   