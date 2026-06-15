using MySql.Data.MySqlClient;

class Program
{
    static string serverConnectionString =
        "server=localhost;" +
        "user=root;" +
        "password=;";

    static string connectionString =
        "server=localhost;" +
        "database=toko_db;" +
        "user=root;" +
        "password=;";

    static void Main()
    {
        try
        {
            CreateDatabase();
            CreateTable();

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== APLIKASI CRUD PRODUK ===");
                Console.WriteLine("1. Tambah Produk");
                Console.WriteLine("2. Lihat Produk");
                Console.WriteLine("3. Ubah Produk");
                Console.WriteLine("4. Hapus Produk");
                Console.WriteLine("5. Keluar");
                Console.Write("Pilih menu: ");

                string? pilihan = Console.ReadLine();

                switch (pilihan)
                {
                    case "1":
                        InsertProduct();
                        break;

                    case "2":
                        ReadProducts();
                        break;

                    case "3":
                        UpdateProduct();
                        break;

                    case "4":
                        DeleteProduct();
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Program selesai.");
                        break;

                    default:
                        Console.WriteLine("Pilihan tidak valid.");
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi error: " + ex.Message);
        }
    }

    static void CreateDatabase()
    {
        using var connection = new MySqlConnection(serverConnectionString);

        connection.Open();

        string query = "CREATE DATABASE IF NOT EXISTS toko_db";

        using var command = new MySqlCommand(query, connection);

        command.ExecuteNonQuery();

        Console.WriteLine("Database toko_db siap digunakan.");
    }

    static void CreateTable()
    {
        using var connection = new MySqlConnection(connectionString);

        connection.Open();

        string query =
            "CREATE TABLE IF NOT EXISTS products " +
            "(" +
            "id INT PRIMARY KEY AUTO_INCREMENT, " +
            "name VARCHAR(100), " +
            "price INT" +
            ")";

        using var command = new MySqlCommand(query, connection);

        command.ExecuteNonQuery();

        Console.WriteLine("Tabel products siap digunakan.");
    }

    static void InsertProduct()
    {
        Console.Write("Masukkan nama produk: ");
        string? name = Console.ReadLine();

        Console.Write("Masukkan harga produk: ");
        string? priceInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || !int.TryParse(priceInput, out int price))
        {
            Console.WriteLine("Input tidak valid.");
            return;
        }

        using var connection = new MySqlConnection(connectionString);

        connection.Open();

        string query =
            "INSERT INTO products(name, price) " +
            "VALUES(@name, @price)";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@price", price);

        command.ExecuteNonQuery();

        Console.WriteLine("Data berhasil ditambah.");
    }

    static void ReadProducts()
    {
        using var connection = new MySqlConnection(connectionString);

        connection.Open();

        string query = "SELECT * FROM products";

        using var command = new MySqlCommand(query, connection);

        using var reader = command.ExecuteReader();

        Console.WriteLine();
        Console.WriteLine("=== DATA PRODUK ===");

        if (!reader.HasRows)
        {
            Console.WriteLine("Belum ada data produk.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine(
                "ID: " + reader["id"] +
                " | Nama: " + reader["name"] +
                " | Harga: Rp" + reader["price"]
            );
        }
    }

    static void UpdateProduct()
    {
        Console.Write("Masukkan ID produk yang ingin diubah: ");
        string? idInput = Console.ReadLine();

        Console.Write("Masukkan nama produk baru: ");
        string? name = Console.ReadLine();

        Console.Write("Masukkan harga produk baru: ");
        string? priceInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id) ||
            string.IsNullOrWhiteSpace(name) ||
            !int.TryParse(priceInput, out int price))
        {
            Console.WriteLine("Input tidak valid.");
            return;
        }

        using var connection = new MySqlConnection(connectionString);

        connection.Open();

        string query =
            "UPDATE products " +
            "SET name = @name, price = @price " +
            "WHERE id = @id";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@price", price);

        int result = command.ExecuteNonQuery();

        if (result > 0)
        {
            Console.WriteLine("Data berhasil diubah.");
        }
        else
        {
            Console.WriteLine("Data tidak ditemukan.");
        }
    }

    static void DeleteProduct()
    {
        Console.Write("Masukkan ID produk yang ingin dihapus: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("ID tidak valid.");
            return;
        }

        using var connection = new MySqlConnection(connectionString);

        connection.Open();

        string query =
            "DELETE FROM products " +
            "WHERE id = @id";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);

        int result = command.ExecuteNonQuery();

        if (result > 0)
        {
            Console.WriteLine("Data berhasil dihapus.");
        }
        else
        {
            Console.WriteLine("Data tidak ditemukan.");
        }
    }
}